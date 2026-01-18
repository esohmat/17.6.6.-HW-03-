using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportGeneratorApp
{
    public class HtmlReport : IReportGenerator
    {
        public string ReportType => "HTML";
        public string Generate() => "Генерация HTML отчета...";
    }
}
