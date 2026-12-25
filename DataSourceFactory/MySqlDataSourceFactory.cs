using Microsoft.Extensions.Logging;

namespace Gears.Data.MySql;

/// <summary>
/// Creates MySql data sources.
/// </summary>
public class MySqlDataSourceFactory : EFCoreDataSourceFactory
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MySqlDataSourceFactory"/> class.
    /// </summary>
    /// <param name="sp">The service provider used to resolve dependencies.</param>
    /// <param name="options">The MySql provider options.</param>
    /// <param name="logFactory">The logger factory used to create loggers.</param>
    public MySqlDataSourceFactory(IServiceProvider sp, MySqlDataSourceOptions options, ILoggerFactory logFactory) : base(sp, options, logFactory)
    {
    }
}
