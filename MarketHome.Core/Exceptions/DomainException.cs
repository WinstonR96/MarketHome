namespace MarketHome.Core.Exceptions
{
    public abstract class DomainException : Exception
    {
        protected DomainException(string message) : base(message)
        {
        }
    }

    public class EntityNotFoundException : DomainException
    {
        public EntityNotFoundException(string entityName, object key)
            : base($"La entidad '{entityName}' con id ({key}) no fue encontrada.") { }
    }

    public class PersistenceException : DomainException
    {
        public PersistenceException(string message) : base(message) { }
    }

    
}
