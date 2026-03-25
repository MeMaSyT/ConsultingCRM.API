using Microsoft.AspNetCore.Http;

namespace ConsultingCRM.Core.Results
{
    public class DbException : Exception
    {
        public static readonly DbException ENTITY_NOT_FOUND = new DbException(StatusCodes.Status404NotFound, "EntityNotFound");
        public static readonly DbException ENTITY_CREATE_ERROR = new DbException(StatusCodes.Status500InternalServerError, "EntityCreateError");

        public int statusCode;
        public DbException(int statusCode, string message) : base(message)
        {
            this.statusCode = statusCode;
        }
    }
}
