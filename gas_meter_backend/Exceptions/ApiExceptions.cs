
namespace gas_meter_backend.Exceptions
{
    // Used when requested data does not exist
    public class NotFoundException : Exception
    {
        public NotFoundException(string message)
            : base(message)
        {
        }
    }

    // Used when the request contains invalid data
    public class BadRequestException : Exception
    {
        public BadRequestException(string message)
            : base(message)
        {
        }
    }

    // Used when the request conflicts with existing data
    public class ConflictException : Exception
    {
        public ConflictException(string message)
            : base(message)
        {
        }
    }

    // Used when authentication is missing or invalid
    public class UnauthorizedException : Exception
    {
        public UnauthorizedException(string message)
            : base(message)
        {
        }
    }

    // Used when the user lacks permission for the requested action
    public class ForbiddenException : Exception
    {
        public ForbiddenException(string message)
            : base(message)
        {
        }
    }
}
