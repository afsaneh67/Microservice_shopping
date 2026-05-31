using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Core.Common
{
    public class CommonSpecParams
    {
        public int _pageSize=10;
        public const int MaxPageSize = 70;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
        }
        public string Sort { get; set; }
        public string Search {  get; set; }
        public int PageIndex {  get; set; }

    }
}
