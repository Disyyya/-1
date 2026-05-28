using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Здоровья_погибшим
{
    public partial class Form1 : Form
    {
        private SqlConnection connection;
        private string connectionString = "Data Source=.;Initial Catalog=ШкольныеКомпьютеры;Integrated Security=True";
        public Form1()
        {
            InitializeComponent();
            ConnectToDatabase();
            InitializeStatusComboBox(); // Инициализация комбобокса статусов
            LoadClassrooms();
            LoadComputers();
            SetupDataGridViews();
        }
        private void ConnectToDatabase()
        {
            connection = new SqlConnection(connectionString);
            try
            {
                connection.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(1);
            }
        }

        private void InitializeStatusComboBox()
        {
            comboBox3.Items.AddRange(new string[] { "Все статусы", "Рабочий", "Требует ремонта", "В ремонте", "Списан" });
            comboBox3.SelectedIndex = 0;
        }

        private void SetupDataGridViews()
        {
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadClassrooms()
        {
            try
            {
                string query = "SELECT ИД_кабинета, Номер_кабинета, Корпус FROM Кабинеты ORDER BY Корпус, Номер_кабинета";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable table = new DataTable();
                adapter.Fill(table);

                // Добавляем строку "Все кабинеты"
                DataRow allRow = table.NewRow();
                allRow["ИД_кабинета"] = -1;
                allRow["Номер_кабинета"] = "Все кабинеты";
                allRow["Корпус"] = "";
                table.Rows.InsertAt(allRow, 0);

                comboBox1.DataSource = table;
                comboBox1.DisplayMember = "Номер_кабинета";
                comboBox1.ValueMember = "ИД_кабинета";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки кабинетов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComputers()
        {
            try
            {
                string query = @"SELECT к.ИД_компьютера, к.Инвентарный_номер, каб.Номер_кабинета, каб.Корпус, 
                                к.Процессор, к.Оперативная_память, к.Статус 
                                FROM Компьютеры к 
                                JOIN Кабинеты каб ON к.ИД_кабинета = каб.ИД_кабинета 
                                WHERE 1=1";

                // Добавляем условия фильтрации
                if (comboBox1.SelectedValue != null && comboBox1.SelectedValue.ToString() != "-1")
                {
                    query += $" AND к.ИД_кабинета = @ClassroomId";
                }

                if (!string.IsNullOrEmpty(comboBox3.Text) && comboBox3.Text != "Все статусы")
                {
                    query += $" AND к.Статус = @Status";
                }

                SqlCommand command = new SqlCommand(query, connection);

                if (comboBox1.SelectedValue != null && comboBox1.SelectedValue.ToString() != "-1")
                {
                    command.Parameters.AddWithValue("@ClassroomId", comboBox1.SelectedValue);
                }

                if (!string.IsNullOrEmpty(comboBox3.Text) && comboBox3.Text != "Все статусы")
                {
                    command.Parameters.AddWithValue("@Status", comboBox3.Text);
                }

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable table = new DataTable();
                adapter.Fill(table);

                dataGridView1.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки компьютеров: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComputerDetails(int computerId)
        {
            try
            {
                string query = "SELECT * FROM Компьютеры WHERE ИД_компьютера = @ComputerId";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ComputerId", computerId);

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

                    dateTimePicker1.Value = reader["Дата_покупки"] != DBNull.Value
                        ? Convert.ToDateTime(reader["Дата_покупки"])
                        : DateTime.Now;

                    dateTimePicker2.Value = reader["Гарантия_до"] != DBNull.Value
                        ? Convert.ToDateTime(reader["Гарантия_до"])
                        : DateTime.Now;

                    textBox8.Text = reader["Примечания"].ToString();

                    if (reader["ИД_кабинета"] != DBNull.Value)
                    {
                        comboBox1.SelectedValue = reader["ИД_кабинета"];
                    }
                }
                reader.Close();

                LoadMaintenanceHistory(computerId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки деталей компьютера: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMaintenanceHistory(int computerId)
        {
            try
            {
                string query = @"SELECT Дата_обслуживания, Тип_обслуживания, Описание, Выполнил 
                               FROM Обслуживание 
                               WHERE ИД_компьютера = @ComputerId 
                               ORDER BY Дата_обслуживания DESC";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ComputerId", computerId);

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable table = new DataTable();
                adapter.Fill(table);

                dataGridView2.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки истории обслуживания: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int computerId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ИД_компьютера"].Value);
                LoadComputerDetails(computerId);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 computerForm = new Form2(connection, null);
            if (computerForm.ShowDialog() == DialogResult.OK)
            {
                LoadComputers();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите компьютер для редактирования", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int computerId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ИД_компьютера"].Value);
            Form2 computerForm = new Form2(connection, computerId);
            if (computerForm.ShowDialog() == DialogResult.OK)
            {
                LoadComputers();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите компьютер для удаления", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить этот компьютер?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int computerId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ИД_компьютера"].Value);

                string deleteMaintenanceQuery = $"DELETE FROM Обслуживание WHERE ИД_компьютера = {computerId}";
                SqlCommand maintenanceCommand = new SqlCommand(deleteMaintenanceQuery, connection);
                maintenanceCommand.ExecuteNonQuery();

                string deleteComputerQuery = $"DELETE FROM Компьютеры WHERE ИД_компьютера = {computerId}";
                SqlCommand computerCommand = new SqlCommand(deleteComputerQuery, connection);
                computerCommand.ExecuteNonQuery();

                LoadComputers();
                ClearComputerDetails();
            }
        }
        private void ClearComputerDetails()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";
            textBox7.Text = "";
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;
            textBox8.Text = "";
            dataGridView2.DataSource = null;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите компьютер для добавления записи об обслуживании", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int computerId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ИД_компьютера"].Value);
            Form3 maintenanceForm = new Form3(connection, computerId);
            if (maintenanceForm.ShowDialog() == DialogResult.OK)
            {
                LoadMaintenanceHistory(computerId);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            LoadComputers();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = comboBox1.Items.Count > 0 ? 0 : -1;

            // Инициализация comboBox3
            if (comboBox3.Items.Count == 0)
            {
                comboBox3.Items.AddRange(new string[] { "Все статусы", "Рабочий", "Требует ремонта", "В ремонте", "Списан" });
            }
            comboBox3.SelectedIndex = comboBox3.Items.Count > 0 ? 0 : -1;

            LoadComputers();
            
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form4 reportsForm = new Form4(connection);
            reportsForm.ShowDialog();
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (connection != null && connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }

        
    }
}
