using System;
using System.Threading;
using System.Threading.Tasks;
using PetaPoco.Core;
using PetaPoco.Providers;

namespace PetaPoco
{
    partial class Database
    {
#if ASYNC
        /// <inheritdoc />
        public async Task<object> InsertAsync(object poco,
                                              string sqlSuffix,
                                              params object[] arguments)
        {
            return await InsertAsync(CancellationToken.None,
                                     poco,
                                     sqlSuffix,
                                     arguments).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<object> InsertAsync(CancellationToken token,
                                              object poco,
                                              string sqlSuffix,
                                              params object[] arguments)
        {
            if (!(_provider is SqlServerDatabaseProvider)
                && !(_provider is PostgreSQLDatabaseProvider)
                && !(_provider is SQLiteDatabaseProvider))
            {
                throw new NotSupportedException(
                    $"Insertions with a SQL suffix are not supported by {_provider.GetType().Name}.");
            }

            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco));
            }

            if (string.IsNullOrWhiteSpace(sqlSuffix))
            {
                throw new ArgumentException(
                    "A SQL suffix is required.", nameof(sqlSuffix));
            }

            var pocoData = PocoData.ForType(poco.GetType(), _defaultMapper);

            return await ExecuteInsertAsync(token,
                                            pocoData.TableInfo.TableName,
                                            pocoData.TableInfo.PrimaryKey,
                                            pocoData.TableInfo.AutoIncrement,
                                            poco,
                                            sqlSuffix,
                                            arguments).ConfigureAwait(false);
        }
#endif
    }
}
