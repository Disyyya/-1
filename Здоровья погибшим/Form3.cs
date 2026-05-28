using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Здоровья_погибшим
{
    public partial class Form3 : Form
    {
        private SqlConnection connection;
        private int computerId;
        public Form3(System.Data.SqlClient.SqlConnection connection, int computerId)
        {
            InitializeComponent();
            this.connection = connection;
            this.computerId = computerId;
            dateTimePicker1.Value = DateTime.Now;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                MessageBox.Show("Укажите тип обслуживания", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string query = "INSERT INTO Обслуживание (ИД_компьютера, Дата_обслуживания, Тип_обслуживания, Описание, Выполнил) " +
                          "VALUES (@ComputerID, @MaintenanceDate, @MaintenanceType, @Description, @PerformedBy)";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ComputerID", computerId);
            command.Parameters.AddWithValue("@MaintenanceDate", dateTimePicker1.Value);
            command.Parameters.AddWithValue("@MaintenanceType", comboBox1.Text);
            command.Parameters.AddWithValue("@Description", richTextBox1.Text);
            command.Parameters.AddWithValue("@PerformedBy", textBox2.Text);

            try
            {
                command.ExecuteNonQuery();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
    
    

