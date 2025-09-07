using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    internal class Logger
    {
        private List<string> Logs = new List<string>();

        public void AddLog(string log)
        {
            Logs.Add($"{DateTime.Now}: {log}");
        }

        public void displaylogs()
        {
            Console.WriteLine("\n######## system logs ########");
            foreach (var log in Logs)
            {
                Console.WriteLine(log);
            }
        }
    }

