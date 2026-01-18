using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportGeneratorApp
{
    public class ExcelReport : IReportGenerator
    {
        public string ReportType => "Excel";
        public string Generate() => "Генерация Excel отчета...";
    }
}
