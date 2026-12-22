using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using Syncfusion.XlsIO;
using Syncfusion.Drawing;


namespace EJ2CoreSampleBrowser.Pages.Excel
{
    public class Slicer : PageModel
    {
        private readonly IWebHostEnvironment _hostingEnvironment;

        public Slicer(IWebHostEnvironment hostingEnvironment)
        {
            _hostingEnvironment = hostingEnvironment;
        }
        public ActionResult OnPost(string view, string Columns1, string Columns2, string SlicerType)
        {
            string basePath = _hostingEnvironment.WebRootPath;

            if (Columns1 == null)
                return null;

            if (SlicerType == "PivotTable")
                return CreatePivotSlicer(basePath, view, Columns1, Columns2);

            if (view == "Input Template")
            {
                ExcelEngine excelEngine = new ExcelEngine();
                FileStream inputStream = new FileStream(basePath + @"/XlsIO/TableSlicer.xlsx", FileMode.Open, FileAccess.Read);
                IWorkbook workbook = excelEngine.Excel.Workbooks.Open(inputStream);

                workbook.Version = ExcelVersion.Xlsx;
                MemoryStream ms = new MemoryStream();
                workbook.SaveAs(ms);
                ms.Position = 0;

                excelEngine.Dispose();

                return File(ms, "Application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "InputTemplate.xlsx");

            }

            else
            {
                string fileName = "TableSlicer.xlsx";

                //Instantiate the spreadsheet creation engine.
                ExcelEngine excelEngine = new ExcelEngine();
                //Instantiate the excel application object.
                IApplication application = excelEngine.Excel;

                FileStream inputStream = new FileStream(basePath + @"/XlsIO/TableSlicer.xlsx", FileMode.Open, FileAccess.Read);
                IWorkbook workbook = application.Workbooks.Open(inputStream);
                IWorksheet sheet = workbook.Worksheets[0];

                IListObject table = sheet.ListObjects[0];

                //Get the column id from the given column name
                int colId1 = GetColumnId(Columns1, table);
                int colId2 = GetColumnId(Columns2, table);

                // Add slicer for the table
                sheet.Slicers.Add(table, colId1, 11, 2);
                sheet.Slicers.Add(table, colId2, 11, 4);

                MemoryStream result = new MemoryStream();
                workbook.SaveAs(result);
                result.Position = 0;

                excelEngine.Dispose();

                return File(result, "Application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);

            }
        }


        private ActionResult CreatePivotSlicer(string basePath, string view, string Columns1, string Columns2)
        {
            using (ExcelEngine excelEngine = new ExcelEngine())
            {
                IApplication application = excelEngine.Excel;
                application.DefaultVersion = ExcelVersion.Excel2016;

                using (FileStream inputStream = new FileStream(basePath + @"/XlsIO/PivotTable.xlsx", FileMode.Open, FileAccess.Read))
                {
                    IWorkbook workbook = application.Workbooks.Open(inputStream);
                    IWorksheet sheet = workbook.Worksheets[1];
                    sheet.Activate();

                    string fileName = "InputTemplate.xlsx";
                    if (view != "Input Template")
                    {
                        IPivotTable pivotTable = sheet.PivotTables[0];
                        int fieldIndex1 = GetFieldIndex(Columns1, pivotTable);
                        int fieldIndex2 = GetFieldIndex(Columns2, pivotTable);
                        sheet.Slicers.Add(pivotTable, fieldIndex1 + 1, 2, 12);
                        sheet.Slicers.Add(pivotTable, fieldIndex2 + 1, 2, 15);
                        fileName = "PivotSlicer.xlsx";
                    }

                    MemoryStream result = new MemoryStream();
                    workbook.SaveAs(result);
                    result.Position = 0;
                    return File(result, "Application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        private static int GetFieldIndex(string fieldName, IPivotTable pivotTable)
        {
            for (int i = 0; i < pivotTable.Fields.Count; i++)
            {
                if (pivotTable.Fields[i].Name == fieldName)
                    return i;
            }
            return 0;
        }

        private int GetColumnId(String columnName, IListObject table)
        {
            int colId = 0;
            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (table.Columns[i].Name == columnName)
                {
                    colId = i + 1;
                    break;
                }
            }
            return colId;
        }
    }
}
