using System.Text;
using Serilog;
using Serilog.Events;

namespace UVCT;

public class Logger
{
    public Logger()
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.File("_log.txt", LogEventLevel.Debug, encoding: Encoding.UTF8)
            .CreateLogger();
    }
}
