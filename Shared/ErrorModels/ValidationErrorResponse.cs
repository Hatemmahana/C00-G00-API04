using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.ErrorModels
{
    public class ValidationErrorResponse
    {
        public int StatusCode { get; set; }
        public IEnumerable<ValidationError> Errors { get; set; } = [];
        public string  ErrorMessage { get; set; }=string.Empty;

        public class ValidationError
        {
            public string Field { get; set; }=string.Empty;
            public IEnumerable<String> Errors { get; set; }=[];
        }
    }
}
