using Presenter;

namespace lab1
{
    /// <summary>
    /// Точка входа приложения с формами.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Запускает главное окно. Если база не открылась, показывает сообщение и выходит.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += ShowError;

            try
            {
                using (Form1 f = new Form1())
                using (MvpConfig.Connect(f))
                {
                    f.LoadRecords();
                    Application.Run(f);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Не удалось открыть базу: " + e.Message, "Ошибка");
            }
        }

        /// <summary>
        /// Показывает сообщение о любой ошибке, которую не поймали в окнах.
        /// </summary>
        /// <param name="sender">Источник ошибки</param>
        /// <param name="e">Данные ошибки</param>
        static void ShowError(object sender, ThreadExceptionEventArgs e)
        {
            MessageBox.Show("Что-то пошло не так: " + e.Exception.Message, "Ошибка");
        }
    }
}
