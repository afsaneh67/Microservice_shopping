using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ordering.Core.Exceptions;
    public class GlobalNotFoundException:ApplicationException
    {
    public GlobalNotFoundException(string name,object key) : base($"Entity {name} {key} was not found")
    {
        
    }
}

