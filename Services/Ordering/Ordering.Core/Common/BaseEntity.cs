using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ordering.Core.Common;
public class BaseEntity
{
    public int Id { get; set; }
    public DateTime DateCreate { get; set; } = DateTime.Now;
    public string? CreateBy { get; set; }
    public DateTime? DateModified { get; set; }
    public string? ModifiedBy { get; set; }
    public int Version { get; set; }
    public bool IsActive { get; set; } = true;
}
