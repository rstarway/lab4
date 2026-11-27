using BusinessLogic;
using lab1;
using Ninject;
using Presenter;

namespace WindowsStartup
{
    /// <summary>Точка запуска оконного приложения и сборки его компонентов.</summary>
    internal static class Program
    {
        /// <summary>Создает контейнер, подключает обработчики и открывает главное окно.</summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += ShowError;

            try
            {
                using IKernel kernel = new StandardKernel(new SimpleConfigModule());
                ILogic logic = kernel.Get<ILogic>();
                using Form1 window = new Form1();
                using RecordPresenter presenter = new RecordPresenter(window, logic);
                window.RecordRequested += id => OpenCard(window, logic, id);
                window.LoadRecords();
                Application.Run(window);
            }
            catch (Exception e)
            {
                MessageBox.Show("Не удалось запустить приложение: " + e.Message, "Ошибка");
            }
        }

        static void OpenCard(Form1 window, ILogic logic, int id)
        {
            using RecordForm card = new RecordForm();
            using RecordCardPresenter presenter = new RecordCardPresenter(card, logic, id);
            if (presenter.Load())
                card.ShowDialog(window);
            else
                window.ShowMissingRecord();
        }

        static void ShowError(object sender, ThreadExceptionEventArgs e)
        {
            MessageBox.Show("Что-то пошло не так: " + e.Exception.Message, "Ошибка");
        }
    }
}
