namespace Shared
{
    /// <summary>
    /// Представление с вводом новой или измененной записи прямо в меню.
    /// </summary>
    public interface IConsoleView : IView
    {
        /// <summary>
        /// Передает данные новой записи.
        /// </summary>
        event Action<RecordDto> AddRequested;

        /// <summary>
        /// Передает новые данные записи с указанным ID.
        /// </summary>
        event Action<RecordDto> EditRequested;

        /// <summary>
        /// Показывает результат добавления или изменения записи.
        /// </summary>
        /// <param name="err">Текст ошибки или пустая строка при успехе.</param>
        /// <param name="message">Сообщение для показа при успехе.</param>
        void ShowSaveResult(string err, string message);
    }
}
