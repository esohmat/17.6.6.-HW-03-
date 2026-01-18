using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportGeneratorApp
{
    public class PdfReport : IReportGenerator
    {
        public string ReportType => "PDF";
        public string Generate() => "Генерация PDF отчета...";
    }
}
