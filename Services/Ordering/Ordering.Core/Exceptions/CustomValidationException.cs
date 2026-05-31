using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation.Results;


namespace Ordering.Core.Exceptions;
    public class CustomValidationException:ApplicationException
    {
    public Dictionary<string, string[]> Errors { get; set; } = new();
    public CustomValidationException():base("one or many validation errors occured") { }
    public CustomValidationException(IEnumerable<ValidationFailure> failures):this()
    {
        Errors = failures.GroupBy(x => x.PropertyName, e => e.ErrorMessage).ToDictionary(k=>k.Key,group=>group.ToArray());
    }

}

