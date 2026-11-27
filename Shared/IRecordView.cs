namespace Shared
{
    /// <summary>
    /// Карточка для ввода и изменения данных одной записи.
    /// </summary>
    public interface IRecordView
    {
        /// <summary>Передает заполненные поля после нажатия «ОК».</summary>
        event Action<RecordDto> SaveRequested;

        /// <summary>Заполняет поля карточки данными существующей записи.</summary>
        /// <param name="record">Данные записи для редактирования.</param>
        void ShowRecord(RecordDto record);

        /// <summary>Закрывает карточку после сохранения или показывает ошибку и оставляет ее открытой.</summary>
        /// <param name="error">Текст ошибки или пустая строка при успехе.</param>
        void ShowSaveResult(string error);
    }
}
