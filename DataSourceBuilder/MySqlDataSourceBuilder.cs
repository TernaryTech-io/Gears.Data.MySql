using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Gears.Data.MySql;

/// <summary>
/// Creates, deletes and migrates the MySql database behind a data source. In MySql a schema
/// is the database itself, so the schema operations aren't supported.
/// </summary>
/// <typeparam name="TData">The MySql data source type.</typeparam>
[DataSourceProvider(DataSourceProvider.MySql)]
public class MySqlDataSourceBuilder<TData> : EFCoreDataSourceBuilder<TData>
    where TData : DbContext, IDatabaseSource
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MySqlDataSourceBuilder{TData}"/> class.
    /// </summary>
    /// <param name="logger">The logger used by the builder.</param>
    /// <param name="contextFactory">The factory used to open data source instances.</param>
    public MySqlDataSourceBuilder(ILogger<MySqlDataSourceBuilder<TData>> logger, MySqlDataSourceFactory contextFactory)
        : base(logger, contextFactory)
    {
    }

}
