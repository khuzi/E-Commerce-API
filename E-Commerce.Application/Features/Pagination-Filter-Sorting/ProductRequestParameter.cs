using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Features
{
    public class ProductRequestParameter
    {
        // ------ Pagination:-
        public int PageNumber { get; set; } = 1;
        private int _pageSize = 10;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > 20 ? 20 : value;
        }

        // -----Search/Filter
        public string? Search { get; set; }
        public Guid? CategoryId { get; set; }
        public decimal? MaxPrice { get; set; }
        public decimal? MinPrice { get; set; }

    }
}
