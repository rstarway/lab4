using BusinessLogic;
using ConsoleApp;
using Ninject;
using Presenter;

try
{
    using IKernel kernel = new StandardKernel(new SimpleConfigModule());
    ConsoleView view = new ConsoleView();
    using RecordPresenter presenter = new RecordPresenter(view, kernel.Get<ILogic>());
    view.Run();
}
catch (Exception e)
{
    Console.WriteLine("Не удалось запустить приложение: " + e.Message);
    Console.ReadLine();
}
