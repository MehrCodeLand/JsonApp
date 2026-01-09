using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;


// first install Newtonsoft.Json !
namespace JsonApp
{
    public class MainApp
    {
        public static void Main()
        {
            var app = new JsonApp("C:\\JsonAppFile\\JsonFile.json");

            app.CreateJsonFile();

            app.WriteData();

            app.ReadJsonFile();
        }
    }
}
