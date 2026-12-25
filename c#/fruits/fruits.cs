using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fruits
{
    class  Fruits
    {
        private string name;
        private double price;

        // これがコンストラクタ
        public Fruits()
        {
            Console.WriteLine("これがインスタンス作成時実行されるはず。");
        }

        public void ShowNameAndPrice()
        {
            Console.WriteLine("名前：{0} 値段：{1}", name, price);
        }
        public string Name
        {
            set
            {name = "商品名：" + value;}
            get{return name;}
        }
        
        public double Price
        {
            set{price = value * 1.1;}
            get{return price;}
        }
    }
}