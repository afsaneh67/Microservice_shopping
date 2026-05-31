using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Core.Common
{
    public class Pagination<T> where T:class
    {
        public int PagrIndex {  get; set; }
        public int PageSize {  get; set; }
        public long PageCount { get; set; }
        public IReadOnlyList<T> Data { get; set; }

        public Pagination(int pagrIndex, int pageSize, long pageCount, IReadOnlyList<T> data)
        {
            PagrIndex = pagrIndex;
            PageSize = pageSize;
            PageCount = pageCount;
            Data = data;
        }
    }
}
