using EasyChatz.Data.MySql;

namespace Forumz.Data.MySql;

/// <summary>Registers MySQL as Forumz's store.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Stores forums in MySQL. Table names are prefixed because a MySQL schema is a database. EasyChatz uses the same database, with its own prefix.
        /// Replaces a factory already registered, so calling a different provider afterwards switches storage.
        /// </summary>
        /// <param name="connectionString">MySQL connection string.</param>
        /// <param name="serverVersion">
        /// Optional MySQL or MariaDB version. Blank uses <c>Database__ServerVersion</c>, then the latest supported MySQL version.
        /// Use <c>mariadb</c> or a value such as <c>10.11.6-mariadb</c> for MariaDB.
        /// </param>
        /// <returns>The same collection.</returns>
        /// <exception cref="ArgumentException"><paramref name="connectionString"/> is null or white space.</exception>
        public IServiceCollection AddForumzMySql(string connectionString, string? serverVersion = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
            MySqlServerVersions.ApplyConfigured(serverVersion);
            services.RemoveAll<IForumDbContextFactory>();
            services.AddSingleton<IForumDbContextFactory>(new ForumzDbContextFactory(connectionString, serverVersion));
            // EasyChatz is a package reference. The published API still takes only the connection string;
            // ApplyConfigured lets that package read Database__ServerVersion once it is updated.
            services.AddEasyChatzMySql(connectionString);
            return services;
        }
    }
}