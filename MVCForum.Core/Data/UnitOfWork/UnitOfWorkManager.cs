namespace MvcForum.Core.Data.UnitOfWork
{
    using Context;
    using Interfaces;
    using Interfaces.UnitOfWork;

    public class UnitOfWorkManager : IUnitOfWorkManager
    {
        private bool _isDisposed;
        private readonly MvcForumContext _context;

        public UnitOfWorkManager(IMvcForumContext context)
        {
            _context = context as MvcForumContext;
        }

        public IUnitOfWork NewUnitOfWork()
        {
            return new UnitOfWork(_context);
        }

        public void Dispose()
        {
            if (!_isDisposed)
            {
                _isDisposed = true;
            }
        }
    }
}
