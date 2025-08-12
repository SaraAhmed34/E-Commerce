using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransferObject.Products
{
    public class ProductQueryParameters
    {
        private const int DefaultPageSize = 5;
        private const int MaxPageSize = 10;
        public int? BrandId { get; set; }
        public int? TypeId { get; set; }
        public ProductSortingOptions SortingOptions { get; set; }
        public string? Search { get; set; }
        public int PageIndex { get; set; }
        private int _PageSize = DefaultPageSize;
        public int PageSize
        {
            get => _PageSize;
            set => _PageSize = value > 0 && value < MaxPageSize ? value : DefaultPageSize;
        }
    }
}
