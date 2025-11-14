using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Reflection.Emit;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // ---------------------------
        // Власний інтерфейс IDisplayable
        // ---------------------------
        // Вимагає наявності методу DisplayInfo() для виводу інформації про об'єкт.
        public interface IDisplayable
        {
            string DisplayInfo();
        }

        public interface ISavable
        {
            void Save();
            void Load();
        }

        // ---------------------------
        // Клас Game — опис однієї гри
        // ---------------------------
        // Реалізує два інтерфейси: IDisplayable і ISavable
        public class Game : IDisplayable, ISavable
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Genre { get; set; }
            public string Developer { get; set; }
            public short Year { get; set; }

            public Game(int id, string name, string genre, string developer, short year)
            {
                Id = id;
                Name = name;
                Genre = genre;
                Developer = developer;
                Year = year;
            }

            // Реалізація IDisplayable
            public string DisplayInfo()
            {
                return $"Гра №{Id}: {Name} | Жанр: {Genre} | Розробник: {Developer} | Рік: {Year}";
            }

            // Реалізація ISavable
            public void Save()
            {
                MessageBox.Show($"Гра '{Name}' збережена!");
            }


            public void Load()
            {
                Console.WriteLine($" Завантажено: {Name}");
            }

            public override string ToString() => DisplayInfo();
        }

        // ---------------------------
        // Клас GameCollection — колекція ігор
        // ---------------------------
        // Реалізує IEnumerable<Game>, має індексатор, Add(), GetEnumerator()
        public class GameCollection : IEnumerable<Game>
        {
            private Game[] items;
            private int count = 0;

            public int Capacity => items.Length;
            public int Count => count;

            public GameCollection(int capacity)
            {
                if (capacity <= 0) throw new ArgumentException("Місткість має бути > 0");
                items = new Game[capacity];
            }

            // Додати нову гру
            public void Add(Game game)
            {
                if (count >= items.Length) throw new InvalidOperationException("Колекція переповнена");
                items[count++] = game;
            }

            // Індексатор для доступу як до масиву
            public Game this[int index]
            {
                get
                {
                    if (index < 0 || index >= count) throw new IndexOutOfRangeException();
                    return items[index];
                }
                set
                {
                    if (index < 0 || index >= count) throw new IndexOutOfRangeException();
                    items[index] = value;
                }
            }

            // Повертає власний енумератор
            public IEnumerator<Game> GetEnumerator()
            {
                return new GameEnumerator(this);
            }

            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

            // Для доступу з енумератора
            internal Game GetAt(int index) => items[index];
            internal int GetCount() => count;
        }

        // ---------------------------
        // Власний Enumerator — реалізація IEnumerator<Game>
        // ---------------------------
        public class GameEnumerator : IEnumerator<Game>
        {
            private GameCollection collection;
            private int position = -1;

            public GameEnumerator(GameCollection collection)
            {
                this.collection = collection;
            }

            public Game Current
            {
                get
                {
                    if (position < 0 || position >= collection.GetCount())
                        throw new InvalidOperationException();
                    return collection.GetAt(position);
                }
            }

            object IEnumerator.Current => Current;

            public bool MoveNext()
            {
                position++;
                return position < collection.GetCount();
            }

            public void Reset()
            {
                position = -1;
            }

            public void Dispose() { }
        }

        // ---------------------------
        // Клас Program — точка входу
        // ---------------------------


        private void button1_Click_1(object sender, EventArgs e)
        {
            string result = "";

            GameCollection games = new GameCollection(5);
            games.Add(new Game(1, "Counter-Strike 2", "Шутер", "Valve", 2023));
            games.Add(new Game(2, "Minecraft", "Пісочниця", "Mojang", 2011));
            games.Add(new Game(3, "The Witcher 3", "RPG", "CD Projekt Red", 2015));
            games.Add(new Game(4, "GTA V", "Екшн", "Rockstar Games", 2013));

            result += "Перелік ігор:\n\n";
            foreach (Game g in games)
            {
                result += g.DisplayInfo() + "\n";
            }

            label1.Text = result;
        }
    }
}


