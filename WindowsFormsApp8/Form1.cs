using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace SimpleWinFormsApp
{
    public partial class Form1 : Form
    {
        // WinAPI импорты с другими именами
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int MessageBoxW(IntPtr hWnd, string text, string caption, uint type);

        [DllImport("user32.dll")]
        private static extern IntPtr FindWindow(string className, string windowName);

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowText(IntPtr hWnd, string text);

        [DllImport("kernel32.dll")]
        private static extern bool Beep(uint freq, uint duration);

        [DllImport("user32.dll")]
        private static extern bool MessageBeep(uint type);

        const uint WM_CLOSE = 0x0010;
        const uint MB_OK = 0x0;

        // Переменные для задания 4
        private Form testForm;
        private TextBox testTextBox;
        private Button testButton;

        public Form1()
        {
            InitializeComponent();
            Text = "4 задания в одном";
            Size = new Size(500, 400);
            StartPosition = FormStartPosition.CenterScreen;

            CreateControls();
        }

        private void CreateControls()
        {
            var btnTask1 = new Button { Text = "1. MessageBox о себе", Location = new Point(20, 20), Size = new Size(200, 40) };
            var btnTask2 = new Button { Text = "2. Управление Блокнотом", Location = new Point(20, 70), Size = new Size(200, 40) };
            var btnTask3 = new Button { Text = "3. Звуковые сигналы", Location = new Point(20, 120), Size = new Size(200, 40) };
            var btnTask4 = new Button { Text = "4. Создать тестовую форму", Location = new Point(20, 170), Size = new Size(200, 40) };
            var btnStyle1 = new Button { Text = "Стиль 1 - Светлый", Location = new Point(240, 170), Size = new Size(100, 40) };
            var btnStyle2 = new Button { Text = "Стиль 2 - Темный", Location = new Point(350, 170), Size = new Size(100, 40) };

            btnTask1.Click += (s, e) => Task1();
            btnTask2.Click += (s, e) => Task2();
            btnTask3.Click += (s, e) => Task3();
            btnTask4.Click += (s, e) => CreateTestForm();
            btnStyle1.Click += (s, e) => ApplyLightStyle();
            btnStyle2.Click += (s, e) => ApplyDarkStyle();

            Controls.AddRange(new Control[] { btnTask1, btnTask2, btnTask3, btnTask4, btnStyle1, btnStyle2 });
        }

        // Задание 1: MessageBox с информацией (используем WinAPI MessageBoxW)
        private void Task1()
        {
            MessageBoxW(IntPtr.Zero, "Имя: Алексей Петров\nВозраст: 28 лет\nРазработчик C#", "О себе", MB_OK);
            MessageBoxW(IntPtr.Zero, "Опыт: 5+ лет\nНавыки: WinAPI, .NET\nПроекты: Desktop приложения", "Навыки", MB_OK);
        }

        // Задание 2: Управление Блокнотом
        private void Task2()
        {
            var notepad = FindWindow("Notepad", null);
            if (notepad != IntPtr.Zero)
            {
                SetWindowText(notepad, "Блокнот - управляется из C# " + DateTime.Now.ToString("HH:mm:ss"));
                MessageBox.Show("Заголовок Блокнота изменен!");
            }
            else
            {
                MessageBox.Show("Блокнот не найден! Запустите его сначала.");
            }
        }

        // Задание 3: Звуковые сигналы
        private void Task3()
        {
            new Thread(() =>
            {
                // Простая мелодия
                Beep(262, 300); Beep(294, 300); Beep(330, 300); Beep(349, 300);
                Beep(392, 300); Beep(440, 300); Beep(494, 300); Beep(523, 500);

                // Случайные тоны
                var rnd = new Random();
                for (int i = 0; i < 8; i++)
                {
                    Beep((uint)rnd.Next(200, 800), 100);
                    Thread.Sleep(50);
                }
            }).Start();
        }

        // Задание 4: Тестовая форма со стилями
        private void CreateTestForm()
        {
            if (testForm != null && !testForm.IsDisposed)
                testForm.Close();

            testForm = new Form
            {
                Text = "Тестовая форма",
                Size = new Size(300, 200),
                StartPosition = FormStartPosition.CenterScreen
            };

            testTextBox = new TextBox
            {
                Location = new Point(20, 20),
                Size = new Size(200, 25),
                Text = "Текстовое поле"
            };

            testButton = new Button
            {
                Location = new Point(20, 60),
                Size = new Size(100, 30),
                Text = "Кнопка"
            };

            testForm.Controls.AddRange(new Control[] { testTextBox, testButton });
            testForm.Show();
        }

        private void ApplyLightStyle()
        {
            if (testForm == null) return;
            testForm.BackColor = Color.White;
            testTextBox.BackColor = Color.LightYellow;
            testButton.BackColor = Color.LightBlue;
        }

        private void ApplyDarkStyle()
        {
            if (testForm == null) return;
            testForm.BackColor = Color.DarkGray;
            testTextBox.BackColor = Color.Black;
            testTextBox.ForeColor = Color.White;
            testButton.BackColor = Color.DarkBlue;
            testButton.ForeColor = Color.White;
        }
    }
}