namespace Frozza.BuildingBlocks.Exceptions;

public class FrozzaException : Exception
{
    public string Code { get; }

    public FrozzaException(string code, string message) : base(message)
    {
        Code = code;
    }
}

public class NotFoundException : FrozzaException
{
    public NotFoundException(string resource, object key)
        : base("not_found", $"{resource} '{key}' was not found.")
    {
    }
}

public class ForbiddenException : FrozzaException
{
    public ForbiddenException(string message = "Access denied.")
        : base("forbidden", message)
    {
    }
}

public class TenantResolutionException : FrozzaException
{
    public TenantResolutionException(string message)
        : base("tenant_resolution", message)
    {
    }
}
