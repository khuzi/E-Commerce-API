using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Features.Pagination_Filter_Sorting
{
    public class CategoryRequestParameter
    {
        // -------Pagination--------
        public int PageNumber { get; set; } = 1;
        private int _pageSize = 10;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > 10 ? 10 : value;
        }

        // ------------ Filter
        public string? Search { get; set; }
    }
}
