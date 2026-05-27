using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;
using System.IO;

namespace Лабораторная_работа_6
{
    public partial class Zametki : Form
    {
        private Dictionary<string, string> notes = new Dictionary<string, string>();
        private readonly string dataFilePath = "notes.json";
        public Zametki()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Заметки";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            LoadNotes(); 
        }

        private void LoadNotes()
        {
            try
            {
                if (File.Exists(dataFilePath))
                {
                    string json = File.ReadAllText(dataFilePath);
                    notes = JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new Dictionary<string, string>();
                    UpdateList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке файла заметок: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveNotes()
        {
            try
            {
                string json = JsonSerializer.Serialize(notes);
                File.WriteAllText(dataFilePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateList()
        {
            listBox1.Items.Clear();
            foreach (var key in notes.Keys)
            {
                listBox1.Items.Add(key);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Текст заметки не может быть пустым!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string content = textBox1.Text;
            string title = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];
            if (title.Length > 20) title = title.Substring(0, 20) + "...";
            if (notes.ContainsKey(title))
            {
                notes[title] = content; 
            }
            else
            {
                notes.Add(title, content); 
            }
            UpdateList();
            SaveNotes();
            MessageBox.Show("Заметка успешно сохранена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void listBoxNotes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                string title = listBox1.SelectedItem.ToString();
                textBox1.Text = notes[title];
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            listBox1.ClearSelected();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                string title = listBox1.SelectedItem.ToString();

                var result = MessageBox.Show($"Вы уверены, что хотите удалить '{title}'?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    notes.Remove(title);
                    UpdateList();
                    SaveNotes();
                    textBox1.Clear();
                }
            }
            else
            {
                MessageBox.Show("Сначала выберите заметку для удаления из списка.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
       
   

