
using Lib.Enums;

namespace Lib.Models
{

    public class DataModel<T>
    {

        public required T Data { get; set; }

        public HttpStatusCode Status { get; set; }

        public string Message { get; set; } = string.Empty;

    }

}