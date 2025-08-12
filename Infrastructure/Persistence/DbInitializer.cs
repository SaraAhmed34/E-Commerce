namespace Persistence
{
    public class DbInitializer(StoreDbContext context,
        StoreIdentityDbContext identityDbContext,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
        : IDbInitializer
    {
        public async Task InitializeAsync()
        {
            try
            {
                ////production 
                //// create DB , seeding Context

                ////Check to see any Pending Migrations
                //if ((await context.Database.GetPendingMigrationsAsync()).Any())
                ////    Apply Migration
                //    await context.Database.MigrateAsync();

                //Development
                //seeding Context

                if (!context.Set<DeliveryMethod>().Any())
                {
                    var TypesData = File.ReadAllText(@"..\infrastructure\Persistence\Data\seeding\delivery.json");
                    var Types = JsonSerializer.Deserialize<List<DeliveryMethod>>(TypesData);

                    if (Types != null && Types.Any())
                    {
                        context.Set<DeliveryMethod>().AddRange(Types);
                    }
                    await context.SaveChangesAsync();
                }

                if (!context.Set<ProductType>().Any())
                {
                    var TypesData = File.ReadAllText(@"..\infrastructure\Persistence\Data\seeding\types.json");
                    var Types = JsonSerializer.Deserialize<List<ProductType>>(TypesData);

                    if (Types != null && Types.Any())
                    {
                        context.Set<ProductType>().AddRange(Types);
                    }
                    await context.SaveChangesAsync();
                }

                if (!context.Set<ProductBrand>().Any())
                {
                    var BrandsData = File.ReadAllText(@"..\infrastructure\Persistence\Data\seeding\brands.json");
                    var Brands = JsonSerializer.Deserialize<List<ProductBrand>>(BrandsData);

                    if (Brands != null && Brands.Any())
                    {
                        context.Set<ProductBrand>().AddRange(Brands);
                    }
                    await context.SaveChangesAsync();
                }

                if (!context.Set<Product>().Any())
                {
                    var ProductsData = File.ReadAllText(@"..\infrastructure\Persistence\Data\seeding\products.json");
                    var Products = JsonSerializer.Deserialize<List<Product>>(ProductsData);

                    if (Products != null && Products.Any())
                    {
                        context.Set<Product>().AddRange(Products);
                    }
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
        }

        public async Task InitializeIdentityAsync()
        {
            //if ((await identityDbContext.Database.GetPendingMigrationsAsync()).Any())
            //    await identityDbContext.Database.MigrateAsync();

            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
            }

            if (!userManager.Users.Any())
            {
                var superAdminUser = new ApplicationUser
                {
                    DisplayName = "Super Admin",
                    Email = "SuperAdmin@gmail.com",
                    UserName = "SuperAdmin",
                    PhoneNumber = "1234567890"
                };

                var adminUser = new ApplicationUser
                {
                    DisplayName = "Admin",
                    Email = "Admin@gmail.com",
                    UserName = "Admin",
                    PhoneNumber = "1234567890"
                };

                await userManager.CreateAsync(superAdminUser, "Passw0rd");
                await userManager.CreateAsync(adminUser, "Passw0rd");

                await userManager.AddToRoleAsync(superAdminUser, "SuperAdmin");
                await userManager.AddToRoleAsync(adminUser, "Admin");


            }
        }
    }
}
