using ConsoleApp;
using Presenter;

ConsoleView view = new ConsoleView();
try
{
    using (MvpConfig.Connect(view))
        view.Run();
}
catch (Exception e)
{
    Console.WriteLine("Не удалось открыть базу: " + e.Message);
    Console.ReadLine();
}
