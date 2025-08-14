using Infrastructure;
using Microsoft.Extensions.Logging;
using NHibernate;
using NHibernate.Cfg;
using NHibernate.Mapping.Attributes;
public interface ISessionFactoryProvider
{
    ISessionFactory SessionFactory { get; }
}
public class SessionFactoryProvider : ISessionFactoryProvider
{
    public ISessionFactory SessionFactory { get; }

    public SessionFactoryProvider(DatabaseOptions options, ILogger<SessionFactoryProvider> logger)
    {
        var cfg = new Configuration();
        cfg.DataBaseIntegration(db =>
        {
            db.ConnectionString = options.ConnectionString;
            db.Dialect<NHibernate.Dialect.SQLiteDialect>();
            db.Driver<NHibernate.Driver.SQLite20Driver>();
            db.LogFormattedSql = true;
            db.LogSqlInConsole = true; 
        });

        //Serialize mapping attributes from the Domain assembly
        var infraAssembly = typeof(EventMap).Assembly;
        var stream = HbmSerializer.Default.Serialize(infraAssembly);
        cfg.AddInputStream(stream);

        SessionFactory = cfg.BuildSessionFactory();
        logger.LogInformation("NHibernate SessionFactory built with Infrastructure mappings.");

    }
}
