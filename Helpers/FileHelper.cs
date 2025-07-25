using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace HelperDemo.Helpers
{
    internal class FileHelper
    {
        public void SaveText(string path, string content)
        {
            File.WriteAllText(path, content);
        }

        public string ReadText(string path)
        {
            return File.Exists(path) ? File.ReadAllText(path) : "找不到檔案";
        }
    }
}
