namespace Shared
{
    /// <summary>
    /// Представление, которое открывает карточку существующей записи.
    /// </summary>
    public interface IRecordView : IView
    {
        /// <summary>
        /// Запрашивает данные карточки по ID.
        /// </summary>
        event Action<int> RecordRequested;

        /// <summary>
        /// Открывает карточку или сообщает, что записи уже нет.
        /// </summary>
        void ShowRecord(RecordDto r);
    }
}
