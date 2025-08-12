namespace Persistence.Repositories
{
    public class BasketRepository(IConnectionMultiplexer connectionMultiplexer)
        : IBasketRepository
    {
        private readonly IDatabase _database = connectionMultiplexer.GetDatabase();
        public async Task<bool> DeleteAsync(string id)=> await _database.KeyDeleteAsync(id);
        public async Task<CustomerBasket?> GetAsync(string id)
        {
            // Get Object From DB
            // Deserialization
            // return

            var basket = await _database.StringGetAsync(id);

            if(basket.IsNullOrEmpty)
                return null;
            return JsonSerializer.Deserialize<CustomerBasket?>(basket!);

        }

        public async Task<CustomerBasket?> UpdateAsync(CustomerBasket Basket, TimeSpan? timeToLive = null)
        {
           var jsonbasket = JsonSerializer.Serialize<CustomerBasket>(Basket);

            var isCreatedOrUpdated = await _database.StringSetAsync(Basket.Id, jsonbasket, timeToLive ?? TimeSpan.FromDays(30));

            return isCreatedOrUpdated ? await GetAsync( Basket.Id) : null;

        }

 
    }
}
