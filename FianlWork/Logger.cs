using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.IO;

namespace FinalWork
{
    internal class Logger
    {
        private string _FilePath = "logs.txt";


        public void MakeALog(string text)
        {
            string log = text + "\n";
            File.AppendAllText(_FilePath, log);
        }
    }
}
