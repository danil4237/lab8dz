//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace lab8
//{
//    public class System1
//    {
//        // Пустой класс для демонстрации
//    }

//    internal class Program1
//    {
//        static void Main(string[] args)
//        {
//            // Эта строка вызовет ОШИБКУ компиляции:
//            // System.Console.WriteLine("Привет!");
//            // Компилятор подумает, что вы имеете в виду MyApp.System,
//            // а в нём нет вложенного класса Console.
//            // Решение — использовать global::
//            global::System.Console.WriteLine("Привет из настоящего System!");
//        }
//    }
//}


