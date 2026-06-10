using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoggingComponent
{
    public interface ILoggerService
    {
        public void Log(string message);
    }
}
