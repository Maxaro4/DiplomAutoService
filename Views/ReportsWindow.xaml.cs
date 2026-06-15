using System.Data;
using System.Windows;
using DiplomAutoService.DAL;
using Microsoft.Win32;
using ClosedXML.Excel;

namespace DiplomAutoService.Views
{
    public partial class ReportsWindow : Window
    {
        private OrderRepository orderRepo = new OrderRepository();
        private SparePartRepository partRepo = new SparePartRepository();

        public ReportsWindow()
        {
            InitializeComponent();
        }

        private void btnOrders_Click(object sender, RoutedEventArgs e)
        {
            dgReport.ItemsSource = orderRepo.GetAllOrders().DefaultView;
        }

        private void btnStock_Click(object sender, RoutedEventArgs e)
        {
            dgReport.ItemsSource = partRepo.GetAllSpareParts().DefaultView;
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnMasters_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataTable report = orderRepo.GetMastersLoadReport();
                dgReport.ItemsSource = report.DefaultView;

                // Подсветка итоговой строки (опционально)
                if (report.Rows.Count > 0)
                {
                    //lblStatus.Text = $"Загружено мастеров: {report.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки отчёта: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ExportToExcel(DataTable dataTable, string defaultFileName)
        {
            if (dataTable == null || dataTable.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel файлы|*.xlsx";
            saveFileDialog.FileName = defaultFileName;
            saveFileDialog.Title = "Сохранить отчёт";

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Report");
                        worksheet.Cell(1, 1).InsertTable(dataTable);
                        worksheet.Columns().AdjustToContents();
                        workbook.SaveAs(saveFileDialog.FileName);
                    }

                    MessageBox.Show($"Отчёт сохранён в файл:\n{saveFileDialog.FileName}",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void btnExportExcel_Click(object sender, RoutedEventArgs e)
        {
            // Пробуем получить источник данных в любом виде
            var itemsSource = dgReport.ItemsSource;

            if (itemsSource == null)
            {
                MessageBox.Show("Нет активного отчёта для экспорта.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DataTable currentData = null;

            // Если это DataView
            if (itemsSource is DataView dataView)
            {
                currentData = dataView.Table;
            }
            // Если это DataTable
            else if (itemsSource is DataTable dataTable)
            {
                currentData = dataTable;
            }
            // Если это что-то другое (например, List<...>)
            else
            {
                MessageBox.Show("Невозможно экспортировать данные этого типа.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (currentData == null || currentData.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ExportToExcel(currentData, "Report.xlsx");
        }
    }
}