using Microsoft.Win32;
using OfficeOpenXml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace TH.DB.HelpClass
{
    public static class ExcelExporter
    {
        public static bool ExportToExcel(IEnumerable data, string defaultFileName = "Report")
        {
            if (data == null)
            {
                MessageBox.Show("Нет данных для экспорта.", "Экспорт в Excel");
                return false;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                DefaultExt = "xlsx",
                FileName = $"{defaultFileName}_{DateTime.Now:yyyyMMdd_HHmmss}"
            };

            if (saveFileDialog.ShowDialog() != true)
                return false;

            using (ExcelPackage excelPackage = new ExcelPackage())
            {
                ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add("Sheet1");

                var dataTable = ToDataTable(data);

                worksheet.Cells["A1"].LoadFromDataTable(dataTable, true);

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                worksheet.Cells[1, 1, 1, dataTable.Columns.Count].Style.Font.Bold = true;
                worksheet.View.RightToLeft = false;

                FileInfo excelFile = new FileInfo(saveFileDialog.FileName);
                excelPackage.SaveAs(excelFile);
            }

            MessageBox.Show($"Данные успешно экспортированы в файл:\n{saveFileDialog.FileName}",
                            "Экспорт в Excel");
            return true;
        }

        private static System.Data.DataTable ToDataTable(IEnumerable data)
        {
            var dataTable = new System.Data.DataTable();
            var properties = GetProperties(data);

            foreach (var prop in properties)
            {
                dataTable.Columns.Add(prop.Name, prop.PropertyType);
            }

            foreach (var item in data)
            {
                var row = dataTable.NewRow();
                foreach (var prop in properties)
                {
                    var value = prop.GetValue(item) ?? DBNull.Value;
                    row[prop.Name] = value;
                }
                dataTable.Rows.Add(row);
            }
            return dataTable;
        }

        private static PropertyInfo[] GetProperties(IEnumerable data)
        {
            var type = data.GetType().GetGenericArguments().First();
            return type.GetProperties();
        }
        public static bool ExportDataGridToExcel(DataGrid dataGrid, string defaultFileName = "Report")
        {
            if (dataGrid == null || dataGrid.ItemsSource == null)
            {
                MessageBox.Show("Нет данных для экспорта.", "Экспорт в Excel");
                return false;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                DefaultExt = "xlsx",
                FileName = $"{defaultFileName}_{DateTime.Now:yyyyMMdd_HHmmss}"
            };

            if (saveFileDialog.ShowDialog() != true)
                return false;
        
            using (ExcelPackage excelPackage = new ExcelPackage())
            {
                ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add("Sheet1");

                int colIndex = 1;
                foreach (var column in dataGrid.Columns)
                {
                    string header = column.Header?.ToString() ?? "";
                    worksheet.Cells[1, colIndex].Value = header;
                    worksheet.Cells[1, colIndex].Style.Font.Bold = true;
                    colIndex++;
                }

                var items = dataGrid.ItemsSource;
                int rowIndex = 2;
                foreach (var item in items)
                {
                    colIndex = 1;
                    foreach (var column in dataGrid.Columns)
                    {
                        var binding = (column as DataGridBoundColumn)?.Binding as Binding;
                        if (binding != null)
                        {
                            string propertyPath = binding.Path.Path;
                            var propValue = GetPropertyValue(item, propertyPath);
                            worksheet.Cells[rowIndex, colIndex].Value = propValue;
                        }
                        colIndex++;
                    }
                    rowIndex++;
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                worksheet.View.RightToLeft = false;

                FileInfo excelFile = new FileInfo(saveFileDialog.FileName);
                excelPackage.SaveAs(excelFile);
            }

            MessageBox.Show($"Данные успешно экспортированы в файл:\n{saveFileDialog.FileName}",
                            "Экспорт в Excel");
            return true;
        }
        private static object GetPropertyValue(object obj, string propertyPath)
        {
            if (obj == null) return null;
            string[] props = propertyPath.Split('.');
            object current = obj;
            foreach (var prop in props)
            {
                if (current == null) return null;
                var propInfo = current.GetType().GetProperty(prop);
                if (propInfo == null) return null;
                current = propInfo.GetValue(current);
            }
            return current;
        }
    }
}
