using System;
using System.IO;
using System.IO.Compression;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace oop14 // Змініть на актуальний namespace вашого проекту
{
    public partial class Form1 : Form
    {
        private string currentPath = "";

        public Form1()
        {
            InitializeComponent();
            LoadDrives();
        }

        private void LoadDrives()
        {
            comboBoxDrives.Items.Clear();
            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                if (drive.IsReady) comboBoxDrives.Items.Add(drive.Name);
            }
        }

        private void UpdateDirectoryContent(string path, string filter = "*")
        {
            try
            {
                currentPath = path;
                txtPath.Text = path;
                lstDirectories.Items.Clear();
                lstFiles.Items.Clear();

                DirectoryInfo di = new DirectoryInfo(path);
                // Пошук з фільтром згідно завдання
                foreach (var dir in di.GetDirectories(filter + "*")) lstDirectories.Items.Add(dir.Name);
                foreach (var file in di.GetFiles(filter + "*")) lstFiles.Items.Add(file.Name);
            }
            catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
        }

        // --- ЛАБОРАТОРНА №28: ОПЕРАЦІЇ ---

        private void btnCreateDir_Click(object sender, EventArgs e)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox("Назва папки:", "Створення");
            if (!string.IsNullOrEmpty(name))
            {
                Directory.CreateDirectory(Path.Combine(currentPath, name));
                UpdateDirectoryContent(currentPath);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstDirectories.SelectedItem != null)
            {
                string path = Path.Combine(currentPath, lstDirectories.SelectedItem.ToString());
                // Рекурсивне видалення з параметром true
                if (MessageBox.Show("Видалити папку з усім вмістом?", "Увага", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    Directory.Delete(path, true);
                    UpdateDirectoryContent(currentPath);
                }
            }
        }

        private void btnCopyFile_Click(object sender, EventArgs e)
        {
            if (lstFiles.SelectedItem == null) return;
            string src = Path.Combine(currentPath, lstFiles.SelectedItem.ToString());
            string dest = src + "_copy";
            File.Copy(src, dest, true);
            UpdateDirectoryContent(currentPath);
        }

        private void btnToggleHidden_Click(object sender, EventArgs e)
        {
            string selected = lstFiles.SelectedItem?.ToString() ?? lstDirectories.SelectedItem?.ToString();
            if (selected == null) return;

            string fullPath = Path.Combine(currentPath, selected);
            FileAttributes attr = File.GetAttributes(fullPath);

            if ((attr & FileAttributes.Hidden) == FileAttributes.Hidden)
                File.SetAttributes(fullPath, attr & ~FileAttributes.Hidden);
            else
                File.SetAttributes(fullPath, attr | FileAttributes.Hidden);

            MessageBox.Show("Атрибут змінено!");
        }

        private async void btnSaveText_Click(object sender, EventArgs e)
        {
            if (lstFiles.SelectedItem == null) return;
            string path = Path.Combine(currentPath, lstFiles.SelectedItem.ToString());
            // Асинхронний запис тексту
            await File.WriteAllTextAsync(path, txtContent.Text);
            MessageBox.Show("Збережено!");
        }

        private void btnZip_Click(object sender, EventArgs e)
        {
            if (lstDirectories.SelectedItem == null) return;
            string dir = Path.Combine(currentPath, lstDirectories.SelectedItem.ToString());
            ZipFile.CreateFromDirectory(dir, dir + ".zip");
            UpdateDirectoryContent(currentPath);
        }

        // --- СТАНДАРТНІ ОБРОБНИКИ ---

        private void btnFilter_Click(object sender, EventArgs e) => UpdateDirectoryContent(currentPath, txtFilter.Text);

        private void comboBoxDrives_SelectedIndexChanged(object sender, EventArgs e) => UpdateDirectoryContent(comboBoxDrives.SelectedItem.ToString());

        private void btnBack_Click(object sender, EventArgs e)
        {
            DirectoryInfo parent = Directory.GetParent(currentPath);
            if (parent != null) UpdateDirectoryContent(parent.FullName);
        }

        private void lstDirectories_DoubleClick(object sender, EventArgs e)
        {
            if (lstDirectories.SelectedItem != null)
                UpdateDirectoryContent(Path.Combine(currentPath, lstDirectories.SelectedItem.ToString()));
        }
        // Метод для перенесення файлів або каталогів
        private void btnMove_Click(object sender, EventArgs e)
        {
            string selected = lstFiles.SelectedItem?.ToString() ?? lstDirectories.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selected)) return;

            string sourcePath = Path.Combine(currentPath, selected);
            string targetFolder = Microsoft.VisualBasic.Interaction.InputBox("Введіть повний шлях до цільової папки:", "Перенесення");

            if (string.IsNullOrEmpty(targetFolder) || !Directory.Exists(targetFolder))
            {
                MessageBox.Show("Шлях не знайдено!");
                return;
            }

            string destPath = Path.Combine(targetFolder, selected);

            try
            {
                if (lstFiles.SelectedItem != null)
                    File.Move(sourcePath, destPath); // Переміщення файлу
                else
                    Directory.Move(sourcePath, destPath); // Переміщення каталогу

                UpdateDirectoryContent(currentPath);
            }
            catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
        }

        // Метод для розпакування ZIP-архівів
        private void btnUnzip_Click(object sender, EventArgs e)
        {
            if (lstFiles.SelectedItem == null) return;
            string zipPath = Path.Combine(currentPath, lstFiles.SelectedItem.ToString());

            if (!zipPath.ToLower().EndsWith(".zip"))
            {
                MessageBox.Show("Виберіть файл формату .zip");
                return;
            }

            // Створюємо шлях для розпакування (ім'я архіву + "_extracted")
            string extractPath = Path.Combine(currentPath, Path.GetFileNameWithoutExtension(zipPath) + "_extracted");

            try
            {
                ZipFile.ExtractToDirectory(zipPath, extractPath);
                UpdateDirectoryContent(currentPath);
                MessageBox.Show("Архів розпаковано в: " + extractPath);
            }
            catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
        }

        private void lstFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstFiles.SelectedItem == null) return;
            string path = Path.Combine(currentPath, lstFiles.SelectedItem.ToString());
            try
            {
                if (new[] { ".txt", ".cs" }.Contains(Path.GetExtension(path).ToLower()))
                    txtContent.Text = File.ReadAllText(path);
            }
            catch { }
        }
    }
}