using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace kosul_4_1
{
    public static class SimAPI
    {
        public static void Start()
        {
            using (var c = new SqliteConnection("Data Source=app.db"))
            {
                c.Open();
                var cmd = c.CreateCommand();
                cmd.CommandText = @"
                    create table if not exists users (id integer, login text, role text);
                    create table if not exists products (id integer, seller text, name text);
                    DELETE FROM users;
                    DELETE FROM products;
                    insert or ignore into users values (1, 'admin', 'admin'), (2, 'user', 'user');
                    insert or ignore into products values (1, 'Ромашка', 'Хлеб'), (2, 'Вектор', 'Мука');";
                cmd.ExecuteNonQuery();
            }

            var listener = new HttpListener();
            listener.Prefixes.Add("http://localhost:8082/");
            listener.Start();

            Task.Run(() =>
            {
                while (true)
                {
                    var ctx = listener.GetContext();
                    string p = ctx.Request.Url.AbsolutePath;
                    string json = p == "/users" ? Q("users") : p == "/products" ? Q("products") : "{\"message\":\"API работает\"}";

                    byte[] b = Encoding.UTF8.GetBytes(json);
                    ctx.Response.ContentType = "application/json";
                    ctx.Response.OutputStream.Write(b, 0, b.Length);
                    ctx.Response.Close();
                }
            });
        }

        static string Q(string tableName)
        {
            var rows = new List<Dictionary<string, object>>();
            using (var c = new SqliteConnection("Data Source=app.db"))
            {
                c.Open();
                var cmd = c.CreateCommand();
                cmd.CommandText = $"select * from {tableName}";
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        var row = new Dictionary<string, object>();
                        for (int i = 0; i < r.FieldCount; i++)
                            row[r.GetName(i)] = r.GetValue(i);
                        rows.Add(row);
                    }
                }
            }
            return JsonSerializer.Serialize(rows);
        }
    }
}