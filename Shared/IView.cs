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
        void ShowRecords(List<RecordDto> list);

        /// <summary>
        /// Показывает записи, найденные поиском.
        /// </summary>
        void ShowSearch(List<RecordDto> list);

        /// <summary>
        /// Показывает сведения о камерах.
        /// </summary>
        void ShowCells(List<int> busy, List<int> free, int cells);

        /// <summary>
        /// Показывает результат сохранения. Пустая ошибка означает успех.
        /// </summary>
        void ShowSaveResult(string err, string message);

        /// <summary>
        /// Показывает, удалось ли удалить запись.
        /// </summary>
        void ShowDeleteResult(bool deleted);
    }
}
