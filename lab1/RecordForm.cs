using Shared;

namespace lab1
{
    /// <summary>
    /// Окно карточки записи: ввод данных. Проверку данных делает бизнес-логика.
    /// </summary>
    public partial class RecordForm : Form, IRecordView
    {
        int recordId;

        /// <inheritdoc/>
        public event Action<RecordDto> SaveRequested;

        /// <summary>
        /// Создает окно карточки, которое можно открывать повторно.
        /// </summary>
        public RecordForm()
        {
            InitializeComponent();
        }

        /// <inheritdoc/>
        public void ShowNewRecord()
        {
            recordId = 0;
            Text = "Новая запись";
            textBox1.Clear();
            textBox2.Clear();
            dateTimePicker1.Value = DateTime.Today;
            textBox3.Clear();
            textBox4.Clear();
            ShowDialog(Owner);
        }

        /// <inheritdoc/>
        public void ShowRecord(RecordDto record)
        {
            recordId = record.ID;
            Text = "Изменение записи";
            textBox1.Text = record.Name;
            textBox2.Text = record.Age.ToString();
            dateTimePicker1.Value = DateTime.Today;
            if (record.Date >= dateTimePicker1.MinDate && record.Date <= dateTimePicker1.MaxDate)
                dateTimePicker1.Value = record.Date;
            textBox3.Text = record.Cause;
            textBox4.Text = record.Cell.ToString();
            ShowDialog(Owner);
        }

        /// <inheritdoc/>
        public void ShowMissingRecord()
        {
            MessageBox.Show(Owner, "Записи уже нет");
        }

        /// <summary>
        /// Кнопка «ОК»: переводит возраст и камеру в числа и передает введенные данные.
        /// </summary>
        /// <param name="sender">Кнопка</param>
        /// <param name="e">Данные события</param>
        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox2.Text, out int age))
            {
                MessageBox.Show("Возраст должен быть числом");
                return;
            }
            if (!int.TryParse(textBox4.Text, out int cell))
            {
                MessageBox.Show("Камера должна быть числом");
                return;
            }

            RecordDto record = new RecordDto();
            record.ID = recordId;
            record.Name = textBox1.Text;
            record.Age = age;
            record.Date = dateTimePicker1.Value.Date;
            record.Cause = textBox3.Text;
            record.Cell = cell;
            SaveRequested?.Invoke(record);
        }

        /// <inheritdoc/>
        public void ShowSaveResult(string error, string message)
        {
            if (error == "")
                DialogResult = DialogResult.OK;
            else
                MessageBox.Show(this, error);
        }
    }
}
