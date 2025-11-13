using MyClass;
using Newtonsoft.Json;
using HtmlAgilityPack;
namespace ISRPO_lab9_shuvalova
{
    internal class Program
    {
        public delegate void MessageHandler(string text);
        static async Task Main()
            
        {/*
            Person2 David = new Person2("David");
            Caracter Geralt = new Caracter { Name = "Geralt", Health = 100 };

            string json = JsonConvert.SerializeObject(Geralt);
            Console.WriteLine("IN JSON: " + json);

            var deser = JsonConvert.DeserializeObject<Caracter>(json);
            Console.WriteLine($"object {deser.Name} - {deser.Health}");
            */
            MessageHandler handler = ShowMessage;
            handler("Hello, world!");
            string nonNullableName = "Ariya";
            string nullableName = null;
            Console.WriteLine(nullableName.Length);

            string name = null;
            string result = name ?? "Default";
            Console.WriteLine(name!.Length);
            Console.WriteLine("enter URL");
            string url = Console.ReadLine();
            int number1 = 5;
            Nullable<int> number2 = 5;
            PrintNull(5);
            //PrintNull(null);

            void PrintNull(int number)
            {
                if (number2.HasValue)
                {
                    Console.WriteLine(number2.Value);
                }
                else
                {
                    Console.WriteLine("Параметр равен null");
                }
            }

            if (string.IsNullOrWhiteSpace(url))
            {
                try 
                {
                    HttpClient client = new HttpClient();
                    string html = await client.GetStringAsync(url);
                    HtmlDocument doc = new HtmlDocument();
                    doc.LoadHtml(html);
                    var TitleNode = doc.DocumentNode.SelectSingleNode("//title");

                    if (TitleNode != null)
                    {
                        Console.WriteLine($"заголовок: {TitleNode.InnerText}");
                    }
                    else
                    {
                        Console.WriteLine("Заголовок страницы не найден");

                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine("error: " + ex.Message);
                }
            }
            else
            {
                Console.WriteLine("url не может быть пустым");
            }



        }
        static void ShowMessage(string message)
        {
            Console.WriteLine($"Сообщение: {message}");
        }
    }
    public class Caracter
    {
        public string Name { get; set; }
        public int Health { get; set; }
    }
}
