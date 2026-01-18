using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportGeneratorApp
{
    public class Program
    {
        public static void Main()
        {
            var service = ReportServiceFactory.CreateDefault();

            Console.WriteLine(service.GenerateReport("PDF"));
            Console.WriteLine(service.GenerateReport("HTML"));
            Console.WriteLine(service.GenerateReport("Excel"));
        }
    }
}