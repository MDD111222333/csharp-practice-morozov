namespace LifeLab.Core;

public class CannotRollbackException : LifeLabException
{
    public CannotRollbackException(string message) : base(message)
    {
    }
}
