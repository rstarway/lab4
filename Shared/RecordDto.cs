namespace Shared
{
    /// <summary>
    /// Данные записи для передачи между представлением и презентером.
    /// </summary>
    public class RecordDto
    {
        /// <summary>
        /// Идентификатор записи. Для новой записи равен нулю.
        /// </summary>
        public int ID { get; set; }
        /// <summary>
        /// ФИО умершего.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Возраст в полных годах.
        /// </summary>
        public int Age { get; set; }
        /// <summary>
        /// Дата поступления.
        /// </summary>
        public DateTime Date { get; set; }
        /// <summary>
        /// Причина смерти.
        /// </summary>
        public string Cause { get; set; }
        /// <summary>
        /// Номер холодильной камеры.
        /// </summary>
        public int Cell { get; set; }
    }
}
