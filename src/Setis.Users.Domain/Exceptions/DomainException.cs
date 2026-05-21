namespace Setis.Users.Domain.Exceptions;

/// <summary>
/// Exceção base para erros de regras de negócio do domínio.
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message)
    {
    }
}
