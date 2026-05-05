using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ordering.Application.Exceptions
{
    public class ValidationException : ApplicationException
    {
        private readonly Dictionary<string, string[]> Errors;
        public ValidationException() : base("one or more error(s) occoued!")
        {
            Errors = new Dictionary<string, string[]>();
        }

        public ValidationException(IEnumerable<ValidationFailure> failures) : this()
        {
            Errors = failures
                .GroupBy(v => v.PropertyName, v => v.ErrorMessage)
                .ToDictionary(f => f.Key, f => f.ToArray());
        }
    }
}
