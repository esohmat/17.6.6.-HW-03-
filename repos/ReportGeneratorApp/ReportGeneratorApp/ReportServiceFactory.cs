using ReportGeneratorApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public static class ReportServiceFactory
{
    public static ReportService CreateDefault()
    {
        var generators = new IReportGenerator[]
        {
                new PdfReport(),
                new HtmlReport(),
                new ExcelReport()
        };

        return new ReportService(generators);
    }
}