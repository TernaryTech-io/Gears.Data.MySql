using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Gears.Data.MySql;

/// <summary>
/// The base data source provider for MySql data sources.
/// </summary>
/// <typeparam name="TData">The MySql data source type operations are delegated to.</typeparam>
/// <typeparam name="TRecord">The record interface (or base type) served by this provider.</typeparam>
[DataSourceProvider(DataSourceProvider.MySql)]
public abstract class MySqlDataSourceProvider<TData, TRecord> : DataSourceProvider<TData, TRecord, Key>
    where TRecord : IRecord
    where TData : DbContext, IDatabaseSource<TRecord, Key>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MySqlDataSourceProvider{TData, TRecord}"/> class.
    /// </summary>
    /// <param name="logger">The logger used by the provider.</param>
    /// <param name="contextFactory">The factory used to open data source instances.</param>
    public MySqlDataSourceProvider(ILogger logger, MySqlDataSourceFactory contextFactory) : base(logger, contextFactory)
    {
    }
    public override IFileStore OpenFileStore()
    {
        return ProviderFactory.OpenFileStore(typeof(MySqlFileStore));
    }
}
