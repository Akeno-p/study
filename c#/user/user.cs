using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserTest
{
    class User
    {
        public string name;
        public int age;

        public void ShowNameAndAge()
        {
            Console.WriteLine("名前：{0} 年齢：{1}", name, age);
        }
        public void InputNameAndAge()
        {
            Console.Write("名前を入力してください。");
            this.name = Console.ReadLine();
            Console.Write("年齢を入力してください。");
            this.age = int.Parse(Console.ReadLine());
        }
    }
}