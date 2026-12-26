# Gears.Data.MySql

MySql provider for Gears.Framework, built on Entity Framework Core (`MySql.EntityFrameworkCore`, Oracle's official provider).

## Usage

Derive a data source and a provider for your record interface:

```csharp
public class CustomerDb : MySqlDataSource<CustomerDb, ICustomerRecord>
{
    public CustomerDb(DatabaseSettings settings, DbContextOptions options, ILogger logger)
        : base(settings, options, logger) { }
}

[DataSourceProvider(DataSourceProvider.MySql)]
public class CustomerProvider : MySqlDataSourceProvider<CustomerDb, ICustomerRecord>
{
    public CustomerProvider(ILogger<CustomerProvider> logger, MySqlDataSourceFactory factory)
        : base(logger, factory) { }
}
```

Then register them:

```csharp
services.UseMySqlDataSource<ICustomerRecord>(s => s
    .UseConnection("Server=localhost;Database=shop;Uid=app;Pwd=..."));

// or from appsettings.json (TernaryData:DataSources:Customers):
services.UseMySqlDataSource<ICustomerRecord>(configuration, "Customers");
```

`UseMySql` is applied for you with the settings' connection string, `ExecutionTimeout` (command timeout), `MaxBatchSize` and `Migrations.Assembly`. Pass a final `options => ...` argument to add logging, interceptors or other `DbContextOptionsBuilder` configuration. See the [Gears.Framework data guide](https://github.com/TernaryTech-io/Gears.Framework/blob/main/docs/gears-data.md) for every setting.

`ICustomerRecord` is your record interface (extending `IRecord`). Concrete record types implementing it are discovered and mapped automatically from the `Db*` attributes in Gears.Framework when `AutoConfigure` is on.

## Mapping

- `Id` is the primary key, stored as `binary(12)`. Other `Key` properties are stored the same way, and `Version` is stored as JSON.
- `[DbTable("Name")]` sets the table name. Without it, the table is the type name with `Naming.TableCasing` applied. MySql has no schemas separate from the database, so `Schema` settings and `[DbTable(Schema = ...)]` don't apply.
- `[DbHasOne]` / `[DbHasMany]` become foreign-key (or many-to-many) relationships. `InverseRelation` (`ToOne`, `ToMany`, `SingleSided`) says what the related type has back, and `InverseProperty` names that navigation. On net10.0, `[DbHasMany(StoreAsCollection = true)]` stores the collection inline instead.
- `[DbOwnsOne]` / `[DbOwnsMany]` are EF owned types, table-split into the owner's table.
- MySql has no `rowversion`, so the `[DbVersion]` property is not mapped.

### Indexes

`[DbIndex]` creates single or composite (`GroupId`) indexes with `Unique`, `IsDecendng` and `Name`. `FilterSql` is ignored, because MySql has no filtered indexes.

## Building the database

`MySqlDataSourceBuilder<TData>` creates and deletes the database, creates tables, and manages EF Core migrations (`CreateMigration`, `ApplyMigrations`, `ListMigrations`, `DeleteMigration`, `GenerateMigrationScript`). `CreateTables` creates only the tables that don't exist yet (with their schemas, indexes and foreign keys), so it's safe to call repeatedly and on a database another data source shares; `UpdateDatabase`/`UpdateTables` do the same, or apply migrations when they're enabled. `DeleteTables` drops only this data source's tables. MySql schemas are databases, so `CreateSchema` does nothing and `DeleteSchema` drops this data source's tables. With `Mode = ExistingDatabase`, nothing is ever dropped.

Owned collections get a single auto-increment key (MySql can't auto-increment EF's default composite key), and `[DbHasMany(StoreAsCollection = true)]` collections of simple values are stored as a JSON array in a text column, because the MySql provider can't read EF primitive collections back.

## Part of Gears.Framework

This library is one piece of [Gears.Framework](https://github.com/TernaryTech-io/Gears.Framework), a framework that simplifies working with data from multiple sources (files, databases and APIs) behind one CRUD-style API (`Fetch`, `Insert`, `Update`, `Upsert`, `Delete`, `AsQueryable`) with attribute-driven auto-configuration.

Targets `net10.0`. Early and actively evolving; APIs may change.

## License

See [LICENSE](https://github.com/TernaryTech-io/Gears.Data.MySql/blob/main/LICENSE).
