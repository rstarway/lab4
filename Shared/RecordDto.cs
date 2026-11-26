namespace Shared
{
    /// <summary>
    /// Данные записи для передачи между представлением и презентером.
    /// </summary>
    public class RecordDto
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public DateTime Date { get; set; }
        public string Cause { get; set; }
        public int Cell { get; set; }
    }
}
