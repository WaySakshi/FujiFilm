using Azure;
using Azure.Core;
using FujiFilmModel.EncryptModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Telerik.Reporting;
using Telerik.Reporting.Processing;

namespace FujiFilmUtility.BcrPrint
{
    public class PrintUtility
    {
        public MemoryStream PrintBarcode(string fileName, List<EncryptViewModel> data)

        {
            // Load the report
            Telerik.Reporting.Report report = LoadReportFromTrdx(fileName);

            // Convert your List<EncryptViewModel> to DataTable
            DataTable dt = ToDataTable(data);

            report.DataSource = dt;

            // Create report source
            var reportSource = new InstanceReportSource { ReportDocument = report };

            // Process the report
            var reportProcessor = new ReportProcessor();

            RenderingResult result = reportProcessor.RenderReport("PDF", reportSource, null);
            // Write the report bytes to MemoryStream

            MemoryStream memoryStream = new MemoryStream(result.DocumentBytes);
            // Reset the position to 0 so it can be read from the beginning

            memoryStream.Position = 0;
            // Return the MemoryStream
            return memoryStream;
        }

        public static DataTable ToDataTable<T>(List<T> items)

        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            // Get all the properties
            var props = typeof(T).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            foreach (var prop in props)
            {
                dataTable.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            }
            foreach (var item in items)
            {
                var values = new object[props.Length];
                for (int i = 0; i < props.Length; i++)
                {
                    values[i] = props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }
            return dataTable;
        }

        private Telerik.Reporting.Report LoadReportFromTrdx(string reportName)
        {
            //string projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory));
            string projectRoot = Directory.GetCurrentDirectory();
            if (projectRoot.Contains("FujiFilm\\FujiFilm"))
            {
                projectRoot = Directory.GetParent(projectRoot).ToString();
            }
            string reportPath = Path.Combine(projectRoot, "FujiFilmUtility", "BcrPrint", "fujifilm.trdx");
            if (!System.IO.File.Exists(reportPath))
            {
                throw new FileNotFoundException("TRDX file not found at: " + reportPath);
            }
            var settings = new System.Xml.XmlReaderSettings
            {
                IgnoreWhitespace = true
            };
            using var xmlReader = System.Xml.XmlReader.Create(reportPath, settings);
            var xmlSerializer = new Telerik.Reporting.XmlSerialization.ReportXmlSerializer();
            return (Telerik.Reporting.Report)xmlSerializer.Deserialize(xmlReader);
        }

    }
}
