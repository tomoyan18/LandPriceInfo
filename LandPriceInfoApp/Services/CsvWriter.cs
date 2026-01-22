using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace LandPriceInfoApp.Services
{
    public class CsvWriter
    {
        public static void Write<T>(string path, IEnumerable<T> data)
        {
            var props = typeof(T).GetProperties();

            using var writer = new StreamWriter(path, false, Encoding.UTF8);

            // ヘッダー
            var headers = props.Select(p =>
            {
                var attr = p.GetCustomAttribute<DisplayNameAttribute>();
                return attr?.DisplayName ?? p.Name;
            });

            writer.WriteLine(string.Join(",", headers));

            foreach(var item in data)
            {
                var values = props.Select(p =>
                {
                    var val = p.GetValue(item)?.ToString() ?? "";
                    return $"\"{val.Replace("\"", "\"\"")}\"";
                });

                writer.WriteLine(string.Join(",", values));
            }
        }


    }
}
