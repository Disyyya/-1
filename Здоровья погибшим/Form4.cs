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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Здоровья_погибшим
{
    public partial class Form4 : Form
    {
        private SqlConnection connection;

        public Form4(System.Data.SqlClient.SqlConnection connection)
        {
            InitializeComponent();
            this.connection = connection;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "";

                if (radioButton1.Checked)
                {
                    query = "SELECT каб.Номер_кабинета, каб.Корпус, COUNT(к.ИД_компьютера) as Количество_компьютеров " +
                            "FROM Кабинеты каб " +
                            "LEFT JOIN Компьютеры к ON каб.ИД_кабинета = к.ИД_кабинета " +
                            "GROUP BY каб.Номер_кабинета, каб.Корпус " +
                            "ORDER BY каб.Корпус, каб.Номер_кабинета";
                }
                else if (radioButton2.Checked)
                {
                    query = "SELECT Статус, COUNT(ИД_компьютера) as Количество_компьютеров " +
                            "FROM Компьютеры " +
                            "GROUP BY Статус " +
                            "ORDER BY Статус";
                }
                else if (radioButton3.Checked)
                {
                    query = "SELECT к.Инвентарный_номер, каб.Номер_кабинета, каб.Корпус, к.Гарантия_до " +
                            "FROM Компьютеры к " +
                            "JOIN Кабинеты каб ON к.ИД_кабинета = каб.ИД_кабинета " +
                            "WHERE к.Гарантия_до BETWEEN GETDATE() AND DATEADD(MONTH, 3, GETDATE()) " +
                            "ORDER BY к.Гарантия_до";
                }
                else if (radioButton4.Checked)
                {
                    query = "SELECT к.Инвентарный_номер, каб.Номер_кабинета, о.Дата_обслуживания, " +
                            "о.Тип_обслуживания, о.Описание, о.Выполнил " +
                            "FROM Обслуживание о " +
                            "JOIN Компьютеры к ON о.ИД_компьютера = к.ИД_компьютера " +
                            "JOIN Кабинеты каб ON к.ИД_кабинета = каб.ИД_кабинета " +
                            "ORDER BY о.Дата_обслуживания DESC";
                }

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable table = new DataTable();
                adapter.Fill(table);

                dataGridView1.DataSource = table;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при формировании отчета: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.DataSource == null || dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel файл (*.xlsx)|*.xlsx";
            saveFileDialog.Title = "Сохранить отчет как Excel файл";
            saveFileDialog.FileName = "Отчет_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Microsoft.Office.Interop.Excel.Application excelApp = new Microsoft.Office.Interop.Excel.Application();
                    excelApp.Workbooks.Add();

                    Microsoft.Office.Interop.Excel._Worksheet worksheet = (Microsoft.Office.Interop.Excel._Worksheet)excelApp.ActiveSheet;

                    for (int i = 1; i < dataGridView1.Columns.Count + 1; i++)
                    {
                        worksheet.Cells[1, i] = dataGridView1.Columns[i - 1].HeaderText;
                    }

                    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    {
                        for (int j = 0; j < dataGridView1.Columns.Count; j++)
                        {
                            worksheet.Cells[i + 2, j + 1] = dataGridView1.Rows[i].Cells[j].Value?.ToString();
                        }
                    }

                    worksheet.Columns.AutoFit();
                    worksheet.SaveAs(saveFileDialog.FileName);
                    excelApp.Quit();

                    MessageBox.Show("Отчет успешно экспортирован", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при экспорте в Excel: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
    
    

