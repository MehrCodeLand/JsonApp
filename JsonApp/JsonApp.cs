using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JsonApp
{
    public class JsonApp
    {
        private string FilePath {get; set;}
        private string? DirPath {  get; set; }

        public JsonApp(string filePath)
        {
            if (String.IsNullOrEmpty(filePath))
                throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));

            try
            {
                FilePath = Path.GetFullPath(filePath);
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Invalid file path.", nameof (filePath), ex);
            }
            DirPath = Path.GetDirectoryName(FilePath)
                ?? throw new ArgumentException("File path must include a directory.", nameof(filePath));
        }

        #region Write Json File

        // create Folder and File in drive C
        public void CreateJsonFile()
        {
            Directory.CreateDirectory(DirPath);
            if (File.Exists(FilePath))
                File.Delete(FilePath);
            using var _ = File.Create(FilePath);
        }

        // create our fake data
        private List<User> CreateData()
        {
            List<User> users = new();
            User user1 = new()
            {
                Username = "mehrshad",
                Password = "1234",
            };

            User user2 = new()
            {
                Username = "Aria",
                Password = "4321",
            };

            users.Add(user1);
            users.Add(user2);

            return users;
        }

        // convert our data to the json file
        private string CreateJsonString()
        {
            return JsonConvert.SerializeObject(CreateData());
        }

        // main function and write all data to json file
        public void WriteData()
        {
            var jsonStr = CreateJsonString();
            File.WriteAllText(FilePath, jsonStr);
        }
        #endregion

        #region Read Json File

        // Find file and deserialize our obj
        public void ReadJsonFile()
        {
            /*
             * NOTIC-> First you must convert JSON file
             * to str to read that!
            */
            string jsonStrFile = File.ReadAllText(FilePath);
            if (String.IsNullOrEmpty(jsonStrFile)) throw new ArgumentNullException("Json File is empty");
            ShowJsonFile(JsonConvert.DeserializeObject<List<User>>(jsonStrFile));
        }

        // show our data to user
        private void ShowJsonFile(List<User> users)
        {
            int userCount = 0;
            foreach (var user in users)
            {
                Console.WriteLine("" +
                    $"User:{userCount++}\n" +
                    $"Username:{user.Username}\n" +
                    $"Password:{user.Password}\n" +
                    $"- - -");
            }
            ShowEndMessage();
        }

        // end message !
        private static void ShowEndMessage()
        {
            Console.WriteLine("\n---MehrCodeLand---");
        }
        #endregion
    }
}
