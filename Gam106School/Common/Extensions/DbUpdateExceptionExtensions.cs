using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace Gam106School.Common.Extensions;

public static class DbUpdateExceptionExtensions
{
    public static bool IsDuplicateKey(this DbUpdateException exception) =>
        exception.InnerException is MySqlException
        {
            ErrorCode: MySqlErrorCode.DuplicateKeyEntry
        };
}
