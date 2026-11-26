namespace Shared
{
    /// <summary>
    /// Запросы представления и методы показа результатов.
    /// </summary>
    public interface IView
    {
        /// <summary>
        /// Запрашивает все записи.
        /// </summary>
        event Action RecordsRequested;

        /// <summary>
        /// Передает данные новой записи.
        /// </summary>
        event Action<RecordDto> AddRequested;

        /// <summary>
        /// Передает новые данные записи с указанным ID.
        /// </summary>
        event Action<RecordDto> EditRequested;

        /// <summary>
        /// Запрашивает удаление записи по ID.
        /// </summary>
        event Action<int> DeleteRequested;

        /// <summary>
        /// Передает текст для поиска по причине смерти.
        /// </summary>
        event Action<string> SearchRequested;

        /// <summary>
        /// Запрашивает сведения о камерах.
        /// </summary>
        event Action CellsRequested;

        /// <summary>
        /// Обновляет список всех записей.
        /// </summary>
        /// <param name="list">Записи для показа в основном списке.</param>
        void ShowRecords(List<RecordDto> list);

        /// <summary>
        /// Показывает записи, найденные поиском.
        /// </summary>
        /// <param name="list">Найденные записи. Пустой список означает, что совпадений нет.</param>
        void ShowSearch(List<RecordDto> list);

        /// <summary>
        /// Показывает сведения о камерах.
        /// </summary>
        /// <param name="busy">Номера занятых камер.</param>
        /// <param name="free">Номера свободных камер.</param>
        /// <param name="cells">Общее количество камер.</param>
        void ShowCells(List<int> busy, List<int> free, int cells);

        /// <summary>
        /// Показывает результат добавления или изменения записи.
        /// </summary>
        /// <param name="err">Текст ошибки или пустая строка при успехе.</param>
        /// <param name="message">Сообщение для показа при успехе.</param>
        void ShowSaveResult(string err, string message);

        /// <summary>
        /// Показывает, удалось ли удалить запись.
        /// </summary>
        /// <param name="deleted">true, если запись удалена.</param>
        void ShowDeleteResult(bool deleted);
    }
}
