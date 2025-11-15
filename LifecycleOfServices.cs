namespace MoviesAPI
{
    public class TransientService
    {
        private readonly Guid _id = Guid.NewGuid();

        public TransientService()
        {
            _id = Guid.NewGuid();
        }

        public Guid GetId() => _id;
    }

    public class ScopedService
    {
        private readonly Guid _id = Guid.NewGuid();

        public ScopedService()
        {
            _id = Guid.NewGuid();
        }

        public Guid GetId() => _id;
    }

    public class SingletonService
    {
        private readonly Guid _id = Guid.NewGuid();

        public SingletonService()
        {
            _id = Guid.NewGuid();
        }

        public Guid GetId() => _id;
    }
}