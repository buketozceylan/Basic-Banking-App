using System.IO;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BankingApp
{
    public static class FileSystemCus
    {
        
        private static readonly string extension = ".txt";

        public static string DataPath()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
            return path;
        }
        public static bool DeleteRow(string file, string targetKey)
        {
            try
            {
                string path = FilePath(file);
                if (!File.Exists(path)) return false;

                var lines = File.ReadAllLines(path, Encoding.UTF8).ToList();

                string searchPattern = targetKey + ",";

                var rowToDelete = lines.Skip(1).FirstOrDefault(line => line.Contains(searchPattern));

                if (rowToDelete != null)
                {
                    lines.Remove(rowToDelete);
                    File.WriteAllLines(path, lines, Encoding.UTF8);
                    return true;
                }

                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public static bool UpdateRow(string file, string targetKey, Dictionary<string, string> newData)
        {
            try
            {
                string path = FilePath(file);
                if (!File.Exists(path)) return false;

                
                var lines = File.ReadAllLines(path, Encoding.UTF8).ToList();
                if (lines.Count < 2) return false;

                
                var titles = lines[0].Split(',');

                
                string searchPattern = targetKey + ",";
                int rowIndex = -1;

                for (int i = 1; i < lines.Count; i++)
                {
                    if (lines[i].Contains(searchPattern))
                    {
                        rowIndex = i;
                        break;
                    }
                }

                if (rowIndex != -1)
                {
                    
                    List<string> newValues = new List<string>();
                    foreach (var title in titles)
                    {
                        
                        newValues.Add(newData.ContainsKey(title) ? newData[title] : "");
                    }

                    
                    lines[rowIndex] = string.Join(",", newValues);
                    File.WriteAllLines(path, lines, Encoding.UTF8);
                    return true;
                }

                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public static string FilePath(string file)
        {
            return Path.Combine(DataPath(), file) + extension;
        }

        private static string ToValueString(Dictionary<string, string> data)
        {
            return string.Join(",", data.Values);
        }

        public static void WriteData(string file, Dictionary<string, string> data)
        {
            string path = FilePath(file);

            string musteriId = data.ContainsKey("id") ? data["id"] : GlobalCus.GenerateId();

            var tempData = new Dictionary<string, string>(data);
            if (tempData.ContainsKey("id")) tempData.Remove("id");

            string dataRow = musteriId + "," + ToValueString(tempData) + "\r\n";

            File.AppendAllText(path, dataRow);
        }

        private static string[] ReadData(string file)
        {
            string path = FilePath(file);
            if (!File.Exists(path)) return Array.Empty<string>();
            return File.ReadAllLines(path, Encoding.UTF8);
        }

        public static List<Dictionary<string, string>> FindAll(string file, string searchData, bool single = false)
        {
            var rows = ReadData(file);
            var foundRows = new List<Dictionary<string, string>>();

            if (rows.Length < 2) return foundRows; 

            var titles = rows[0].Split(','); 
            var dataWithComma = searchData + ",";

            
            for (int i = 1; i < rows.Length; i++)
            {
                if (rows[i].Contains(dataWithComma))
                {
                    var dRow = new Dictionary<string, string>();
                    var dataColumns = rows[i].Split(',');

                    
                    for (int j = 0; j < Math.Min(titles.Length, dataColumns.Length); j++)
                    {
                        dRow[titles[j].Trim()] = dataColumns[j].Trim();
                    }

                    foundRows.Add(dRow);
                    if (single) return foundRows;
                }
            }
            return foundRows;
        }

        public static Dictionary<string, string> FindOne(string file, string data)
        {
            var result = FindAll(file, data, true);
            return result.Count == 0 ? new Dictionary<string, string>() : result[0];
        }
    }
}