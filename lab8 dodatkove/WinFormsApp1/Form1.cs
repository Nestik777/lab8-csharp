using System;
using System.Collections;
using System.Windows.Forms;
namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ss = "";

            MyBook[] mbs1 = new MyBook[5];
            mbs1[0] = new MyBook(7, "Еріх Марія Ремарк", "Три товариші", "Ранок", 1981);
            mbs1[1] = new MyBook(9, "Всеволод Нестайко", "У країні сонячних зайчиків", "Ранок", 1961);
            mbs1[2] = new MyBook(2, "С.І.Баскаков", "Радиотехнические цепи и сигналы", "Вища школа", 2000);
            mbs1[3] = new MyBook(5, "Джеймс Кервуд", "Грізні Казан", "Молодь", 1962);
            mbs1[4] = new MyBook(4, "Ю.П.Пармузин", "Осторожно - пума", "Мисль", 1978);

            ss += "Виведення засобами класу MyBooks несортованого масиву\n\n";
            foreach (MyBook b in mbs1)
                if (b != null) ss += b + "\n";

            Array.Sort(mbs1);
            ss += "\nВиведення засобами класу MyBooks масиву, який посортовано по полю Номер книги\n\n";
            foreach (MyBook b in mbs1)
                if (b != null) ss += b + "\n";

            Array.Sort(mbs1, new bookNameComparer());
            ss += "\nВиведення засобами класу MyBooks масиву, який посортовано по полю Назва книги\n\n";
            foreach (MyBook b in mbs1)
                if (b != null) ss += b + "\n";

            Array.Sort(mbs1, new bookAvtorComparer());
            ss += "\nВиведення засобами класу MyBooks масиву, який посортовано по полю Автор книги\n\n";
            foreach (MyBook b in mbs1)
                if (b != null) ss += b + "\n";

            label1.Text = ss;
        }
        public class MyBook : IComparable
        {
            public int Nomer { get; set; }
            public string Avtor { get; set; }
            public string Nazva { get; set; }
            public string Vydav { get; set; }
            public int Rik { get; set; }

            public MyBook(int n, string a, string name, string vyd, int r)
            {
                Nomer = n;
                Avtor = a;
                Nazva = name;
                Vydav = vyd;
                Rik = r;
            }

            public int CompareTo(object obj)
            {
                MyBook b = obj as MyBook;
                return this.Nomer.CompareTo(b.Nomer);
            }

            public override string ToString()
            {
                return "Книга №" + Nomer + " Автор: " + Avtor + " Назва: " + Nazva +
                       " Видавництво: " + Vydav + " Рік: " + Rik;
            }
        }

        public class bookNameComparer : IComparer
        {
            public int Compare(object x, object y)
            {
                MyBook a = x as MyBook;
                MyBook b = y as MyBook;
                return string.Compare(a.Nazva, b.Nazva);
            }
        }

        public class bookAvtorComparer : IComparer
        {
            public int Compare(object x, object y)
            {
                MyBook a = x as MyBook;
                MyBook b = y as MyBook;
                return string.Compare(a.Avtor, b.Avtor);
            }
        }
    }
}
