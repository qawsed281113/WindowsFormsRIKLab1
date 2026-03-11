using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp
{
    public partial class Form1 : Form
    {
        private string currentFilePath = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Перевіряємо, чи файл вже існує на диску
            if (string.IsNullOrEmpty(currentFilePath))
            {
                // Якщо файл новий (шляху немає), викликаємо "Зберегти як"
                SaveAsFile();
            }
            else
            {
                // Якщо шлях є, просто зберігаємо зміни
                try
                {
                    // Для звичайного тексту використовуємо:
                    File.WriteAllText(currentFilePath, richTextBox1.Text);

                    // АБО, якщо  зберегти форматування (жирний, курсив), використовувати:
                    // richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);

                    MessageBox.Show("Файл збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка при збереженні: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }        }
        private void SaveAsFile()
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Текстові файли (*.txt)|*.txt|Всі файли (*.*)|*.*";
                saveFileDialog.Title = "Зберегти файл як...";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = saveFileDialog.FileName;

                    // Зберігаємо текст
                    File.WriteAllText(currentFilePath, richTextBox1.Text);

                    MessageBox.Show("Файл успішно створено та збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Дія для кнопки "Новий"
            {
                // 1. Перевіряємо, чи є в полі текст, який може бути не збережений
                if (!string.IsNullOrEmpty(richTextBox1.Text))
                {
                    DialogResult result = MessageBox.Show(
                        "Бажаєте зберегти зміни перед створенням нового файлу?",
                        "Попередження",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        // Викликаємо метод збереження, який ми написали раніше
                        button3_Click(sender, e);
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        // Якщо натиснуто "Скасувати" — просто виходимо з методу, нічого не очищаючи
                        return;
                    }
                }

                // 2. Очищення редактора та скидання шляху
                richTextBox1.Clear();
                currentFilePath = "";

                // Опціонально: оновлюємо заголовок вікна
                this.Text = "Новий текстовий файл — Редактор";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Дія для кнопки "Відкрити"
            // Використовуємо OpenFileDialog для вибору файлу
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                // Налаштування фільтрів (щоб бачити лише текстові файли)
                openFileDialog.Filter = "Текстові файли (*.txt)|*.txt|Усі файли (*.*)|*.*";
                openFileDialog.Title = "Оберіть файл для відкриття";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // 1. Зберігаємо шлях до обраного файлу в нашу змінну
                        currentFilePath = openFileDialog.FileName;

                        // 2. Зчитуємо весь текст із файлу
                        string fileContent = File.ReadAllText(currentFilePath);

                        // 3. Виводимо текст у richTextBox
                        richTextBox1.Text = fileContent;

                        // Опціонально: змінюємо заголовок форми, щоб було видно назву файлу
                        this.Text = $"Редактор — {Path.GetFileName(currentFilePath)}";
                    }
                    catch (Exception ex)
                    {
                        // Обробка помилок (наприклад, якщо файл зайнятий іншою програмою)
                        MessageBox.Show("Не вдалося відкрити файл: " + ex.Message, "Помилка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!string.IsNullOrEmpty(richTextBox1.Text))
            {
                DialogResult result = MessageBox.Show(
                    "Ви впевнені, що хочете вийти? Незбережені дані будуть втрачені.",
                    "Підтвердження виходу",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    // Користувач підтвердив вихід
                }
                else if (result == DialogResult.No)
                {
                    // Користувач хоче зберегти файл перед виходом
                    e.Cancel = true; // Скасовуємо закриття
                    button3_Click(sender, e); // Викликаємо ваш метод збереження
                }
                else
                {
                    // Користувач натиснув "Скасувати" — просто залишаємо вікно відкритим
                    e.Cancel = true;
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont != null)
            {
                Font currentFont = richTextBox1.SelectionFont;
                FontStyle newFontStyle;

                // Перевіряємо, чи вже встановлено жирний стиль
                if (currentFont.Bold)
                {
                    // Якщо так — прибираємо його (залишаємо інші стилі, як-от курсив, якщо вони є)
                    newFontStyle = currentFont.Style & ~FontStyle.Bold;
                }
                else
                {
                    // Якщо ні — додаємо жирний до існуючих стилів
                    newFontStyle = currentFont.Style | FontStyle.Bold;
                }

                // Застосовуємо новий стиль до виділеного фрагмента
                richTextBox1.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newFontStyle);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont != null)
            {
                Font currentFont = richTextBox1.SelectionFont;
                FontStyle newFontStyle;

                // Перевіряємо, чи вже встановлено курсив (Italic)
                if (currentFont.Italic)
                {
                    // Вимикаємо курсив, зберігаючи інші стилі (наприклад, жирний)
                    newFontStyle = currentFont.Style & ~FontStyle.Italic;
                }
                else
                {
                    // Вмикаємо курсив
                    newFontStyle = currentFont.Style | FontStyle.Italic;
                }

                // Застосовуємо оновлений стиль
                richTextBox1.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newFontStyle);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont != null)
            {
                Font currentFont = richTextBox1.SelectionFont;
                FontStyle newFontStyle;

                // Перевіряємо, чи текст уже підкреслений
                if (currentFont.Underline)
                {
                    // Вимикаємо підкреслення за допомогою бітового "НЕ"
                    newFontStyle = currentFont.Style & ~FontStyle.Underline;
                }
                else
                {
                    // Додаємо підкреслення до існуючих стилів
                    newFontStyle = currentFont.Style | FontStyle.Underline;
                }

                // Застосовуємо зміни
                richTextBox1.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newFontStyle);
            }
        }

    }

}