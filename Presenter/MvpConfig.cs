using BusinessLogic;
using Ninject;
using Shared;

namespace Presenter
{
    /// <summary>
    /// Точка сборки MVP. Соединяет представление с бизнес-логикой через презентер.
    /// </summary>
    public static class MvpConfig
    {
        /// <summary>
        /// Создает контейнер и подключает презентер к представлению.
        /// </summary>
        /// <param name="view">Консольное или оконное представление.</param>
        /// <returns>Подключение, которое нужно освободить при закрытии представления.</returns>
        public static IDisposable Connect(IView view)
        {
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            try
            {
                RecordPresenter presenter = new RecordPresenter(view, kernel.Get<ILogic>());
                return new Connection(kernel, presenter);
            }
            catch
            {
                kernel.Dispose();
                throw;
            }
        }
        sealed class Connection : IDisposable
        {
            readonly IKernel kernel;
            readonly RecordPresenter presenter;

            public Connection(IKernel kernel, RecordPresenter presenter)
            {
                this.kernel = kernel;
                this.presenter = presenter;
            }

            public void Dispose()
            {
                presenter.Dispose();
                kernel.Dispose();
            }
        }
    }
}
