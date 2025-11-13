using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;

namespace ISRPO_lab9_Delegate
{
    internal class Program
    {
        public delegate void MessageHandler(string text);
        public delegate void NumberHandler(int number);


        public delegate void Temperature(string message);
        public delegate void MotionEventHandler(string message);
        public class TempSensor
        {
            public event Temperature OnOverheat;

            public void CheckTemp(int CurrentTemp)
            {
                if (CurrentTemp > 30) OnOverheat?.Invoke($"температура критическая - {CurrentTemp}");
                else Console.WriteLine("Температура в норме!");
            }
        }
            
        public class MotionSensor
        {
          public event MotionEventHandler OnMotionDetected;

            public void DetectMotin(bool IsMotion)
            {
                    if (IsMotion) OnMotionDetected.Invoke("Обнаружено движение в коридоре");
            }
        }
            public class Notifier
            {
                public static void SendTemp(string message)
                {
                    Console.WriteLine($"уведомление: {message} ");
                }
                public static void LogMotionEvent(string message)
                {
                    Console.WriteLine($"[Лог] {message} (Время: {DateTime.Now})");
                }
            }
        public class SmartLight
        {
            private bool IsOn = false;
            public void TurnOn(string message)
            {
                if (!IsOn)
                {
                    IsOn = true;
                    Console.WriteLine("[Лампочка] Включена! (Триггер: Движение)");
                }
            }
            public void TurnOff()
            {
                if (IsOn)
                {
                    IsOn = false;
                    Console.WriteLine("[Лампочка] выключена (прошло время без движения)");
                }
            }
        }

        
        static void Main(string[] args)
        {
            /*
            MessageHandler handler = ShowMsg;
            handler("hi");
            NumberHandler num = Doublenumber;
            num(2);
            NumberHandler num2 = sqre;
            num2(6);
            
            player plr = new();
           
            plr.OnDeath += ShowGameOver;
            plr.OnDeath += ShowEnemy;
            plr.TakeDamage(100);


*/
            string GetUserName(int id)
            {
                return id == 1 ? "Alice" : null;
            }
            var user = GetUserName(1);
            Console.WriteLine(user?.ToUpper());
            Console.WriteLine("Введите текст: ");
            string input = Console.ReadLine();
            if (input != null) Console.WriteLine($"Ваш текст: {input}");
            else Console.WriteLine("Вы ничего не ввели :(");
            /*List<string> names = new() { "Henry", null, "Kevin" };
            foreach (var name in names) Console.WriteLine(name.Length ?? 0);
            */
            var Tempsensor = new TempSensor();
            var motionSensor = new MotionSensor();
            var light = new SmartLight();


            Tempsensor.OnOverheat += Notifier.SendTemp;
            motionSensor.OnMotionDetected += Notifier.LogMotionEvent;
            motionSensor.OnMotionDetected += light.TurnOn;


            Console.WriteLine("~~~~~WELCOME TO SMART HOME~~~~~");
           /* Tempsensor.CheckTemp(15);
            Tempsensor.CheckTemp(75);
            motionSensor.DetectMotin(false);*/
            motionSensor.DetectMotin(true);
            Console.WriteLine();
            motionSensor.DetectMotin(true);
            light.TurnOn("Обнаружено движение");
            Thread.Sleep(3000);
            light.TurnOff();


        }
        static void ShowGameOver() => Console.WriteLine("game over");
        static void ShowEnemy() => Console.WriteLine("Enemy celebrate");

        static void ShowMsg(string message)
        {
            Console.WriteLine(message);
        }
        static void Doublenumber(int number) => Console.WriteLine($"число удвоено {number * 2}");
        static void sqre(int number) => Console.WriteLine($"квадрат числа {number * number}");
    }
}
