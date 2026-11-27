using BusinessLogic;
using ConsoleApp;
using lab1;
using Ninject;
using Presenter;
using Shared;

namespace Startup
{
    /// <summary>Выбирает интерфейс и подключает оба презентера к одной бизнес-логике.</summary>
    internal static class Program
    {
        /// <summary>Запускает консольный или оконный интерфейс по выбору пользователя.</summary>
        [STAThread]
        static void Main()
        {
            string mode = ChooseMode();
            if (mode == "0")
                return;

            try
            {
                using IKernel kernel = new StandardKernel(new SimpleConfigModule());
                ILogic logic = kernel.Get<ILogic>();
                if (mode == "1")
                {
                    ConsoleView console = new ConsoleView();
                    Run(logic, console, console, console.Run);
                }
                else
                {
                    ApplicationConfiguration.Initialize();
                    Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
                    Application.ThreadException += ShowError;
                    using Form1 window = new Form1();
                    using RecordForm card = new RecordForm { Owner = window };
                    Run(logic, window, card, () =>
                    {
                        window.LoadRecords();
                        Application.Run(window);
                    });
                }
            }
            catch (Exception e)
            {
                if (mode == "1")
                    Console.WriteLine("Не удалось запустить приложение: " + e.Message);
                else
                    MessageBox.Show("Не удалось запустить приложение: " + e.Message, "Ошибка");
            }
        }

        static string ChooseMode()
        {
            Console.WriteLine("1 - консоль");
            Console.WriteLine("2 - оконное приложение");
            Console.WriteLine("0 - выход");
            while (true)
            {
                Console.Write("> ");
                string mode = Console.ReadLine()?.Trim();
                if (mode == null || mode == "0")
                    return "0";
                if (mode == "1" || mode == "2")
                    return mode;
                Console.WriteLine("Введите 1, 2 или 0.");
            }
        }

        static void Run(ILogic logic, IView view, IRecordView card, Action start)
        {
            using RecordPresenter presenter = new RecordPresenter(view, logic);
            using RecordCardPresenter cardPresenter = new RecordCardPresenter(card, logic);
            view.RecordRequested += OpenRecord;
            try
            {
                start();
            }
            finally
            {
                view.RecordRequested -= OpenRecord;
            }

            void OpenRecord(int id)
            {
                if (!cardPresenter.Open(id))
                    presenter.LoadRecords();
            }
        }

        static void ShowError(object sender, ThreadExceptionEventArgs e)
        {
            MessageBox.Show("Что-то пошло не так: " + e.Exception.Message, "Ошибка");
        }
    }
}
