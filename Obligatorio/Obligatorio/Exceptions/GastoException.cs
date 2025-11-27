using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.Exceptions
{
    public class GastoException : Exception
    {
        public GastoException() { }
        public GastoException(string message) : base(message) { }

        public GastoException(string message, Exception ex)
            : base(message, ex) { }
    }
}
