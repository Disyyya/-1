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
    public partial class Form2 : Form
    {
        private SqlConnection connection;
        private int? computerId;
        public Form2(System.Data.SqlClient.SqlConnection connection, object value)
        {
            InitializeComponent();
            this.connection = connection;
            this.computerId = computerId;
            LoadClassrooms();
            LoadStatusComboBox();

            if (computerId.HasValue)
            {
                LoadComputerData();
                this.Text = "Редактирование компьютера";
            }
            else
            {
                this.Text = "Добавление компьютера";
            }
        }
        private void LoadClassrooms()
        {
            string query = "SELECT ИД_кабинета, Номер_кабинета, Корпус FROM Кабинеты ORDER BY Корпус, Номер_кабинета";
            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            System.Data.DataTable table = new System.Data.DataTable();
            adapter.Fill(table);

            comboBox1.DataSource = table;
            comboBox1.DisplayMember = "Номер_кабинета";
            comboBox1.ValueMember = "ИД_кабинета";
        }
        private void LoadStatusComboBox()
        {
            comboBox2.Items.Clear();
            comboBox2.Items.AddRange(new string[] {
        "Рабочий",
        "Требует ремонта",
        "В ремонте",
        "Списан"
    });
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList; // Запретить ручной ввод
        }

        private void LoadComputerData()
        {
            string query = $"SELECT * FROM Компьютеры WHERE ИД_компьютера = {computerId.Value}";
            SqlCommand command = new SqlCommand(query, connection);
            SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                textBox1.Text = reader["Инвентарный_номер"].ToString();
                textBox2.Text = reader["Процессор"].ToString();
                textBox3.Text = reader["Оперативная_память"].ToString();
                textBox4.Text = reader["Жесткий_диск"].ToString();
                textBox5.Text = reader["Операционная_система"].ToString();
                textBox6.Text = reader["IP_адрес"].ToString();
                textBox7.Text = reader["MAC_адрес"].ToString();
                dateTimePicker1.Value = reader["Дата_покупки"] != DBNull.Value ? Convert.ToDateTime(reader["Дата_покупки"]) : DateTime.Now;
                dateTimePicker2.Value = reader["Гарантия_до"] != DBNull.Value ? Convert.ToDateTime(reader["Гарантия_до"]) : DateTime.Now;
                comboBox2.Text = reader["Статус"].ToString();
                textBox8.Text = reader["Примечания"].ToString();

                if (reader["ИД_кабинета"] != DBNull.Value)
                {
                    comboBox1.SelectedValue = reader["ИД_кабинета"];
                }
            }
            reader.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите инвентарный номер", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Выберите кабинет", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string query;
            if (computerId.HasValue)
            {
                query = $"UPDATE Компьютеры SET " +
                       $"Инвентарный_номер = @InventoryNumber, " +
                       $"ИД_кабинета = @ClassroomID, " +
                       $"Процессор = @Processor, " +
                       $"Оперативная_память = @RAM, " +
                       $"Жесткий_диск = @HDD, " +
                       $"Операционная_система = @OS, " +
                       $"IP_адрес = @IPAddress, " +
                       $"MAC_адрес = @MACAddress, " +
                       $"Дата_покупки = @PurchaseDate, " +
                       $"Гарантия_до = @WarrantyExpire, " +
                       $"Статус = @Status, " +
                       $"Примечания = @Notes " +
                       $"WHERE ИД_компьютера = {computerId.Value}";
            }
            else
            {
                query = "INSERT INTO Компьютеры (" +
                       "Инвентарный_номер, ИД_кабинета, Процессор, Оперативная_память, Жесткий_диск, Операционная_система, " +
                       "IP_адрес, MAC_адрес, Дата_покупки, Гарантия_до, Статус, Примечания) " +
                       "VALUES (" +
                       "@InventoryNumber, @ClassroomID, @Processor, @RAM, @HDD, @OS, " +
                       "@IPAddress, @MACAddress, @PurchaseDate, @WarrantyExpire, @Status, @Notes)";
            }

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@InventoryNumber", textBox1.Text.Trim());
            command.Parameters.AddWithValue("@ClassroomID", comboBox1.SelectedValue);
            command.Parameters.AddWithValue("@Processor", textBox2.Text.Trim());
            command.Parameters.AddWithValue("@RAM", textBox3.Text.Trim());
            command.Parameters.AddWithValue("@HDD", textBox4.Text.Trim());
            command.Parameters.AddWithValue("@OS", textBox5.Text.Trim());
            command.Parameters.AddWithValue("@IPAddress", textBox6.Text.Trim());
            command.Parameters.AddWithValue("@MACAddress", textBox7.Text.Trim());
            command.Parameters.AddWithValue("@PurchaseDate", dateTimePicker1.Value);
            command.Parameters.AddWithValue("@WarrantyExpire", dateTimePicker2.Value);
            command.Parameters.AddWithValue("@Status", comboBox2.Text);
            command.Parameters.AddWithValue("@Notes", textBox8.Text);

            try
            {
                command.ExecuteNonQuery();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    MessageBox.Show("Компьютер с таким инвентарным номером уже существует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
    
    

