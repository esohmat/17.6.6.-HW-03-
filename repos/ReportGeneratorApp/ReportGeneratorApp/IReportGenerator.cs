using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportGeneratorApp
{
    public interface IReportGenerator
    {
        string ReportType { get; }
        string Generate();
    }
}
