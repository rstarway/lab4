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
        public static IDisposable Connect(IView view)
        {
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            try
            {
                new RecordPresenter(view, kernel.Get<ILogic>());
                return kernel;
            }
            catch
            {
                kernel.Dispose();
                throw;
            }
        }
    }
}
