using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace TROKER
{
    internal class Program
    {

        static void Main()
        {
            string logPath = @"C:\StartupLog.txt";

            string log = $"{DateTime.Now}\n";

            File.AppendAllText(logPath, log);
        }
    }
}

