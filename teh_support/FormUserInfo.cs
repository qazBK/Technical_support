using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace teh_support
{
    public partial class FormUserInfo : Form
    {
        private User currentUser;
        public FormUserInfo(User user)
        {
            currentUser = user;
            InitializeComponent();
            lbInfo.Text = loadForm();
            stayylerForm();

        }

        private void stayylerForm()
        {
            lbIcom.Location = new Point((300 - lbIcom.Width) / 2, 50);
            lbUsName.Location = new Point((300 - lbUsName.Width) / 2, 130);
            lbInfo.Location = new Point((300 - lbInfo.Width) / 2, 180);
            lbPs.Location = new Point((300 - lbPs.Width) / 2, 300);
        }

        private string loadForm()
        {
            lbUsName.Text = currentUser.Username;

            string role = currentUser.Role.Name;

            lbIcom.ForeColor = Color.Gray;
            //lbIcom.Font = new Font(lbIcom.Font, FontStyle.Regular);

            lbIcom.Text = role switch
            {
                "Администратор" => "👑",
                "Инженер" => "💻",
                "Клиент" => "👤",
                _ => "❓"
            };
            string registrationDate = currentUser.CreatedAt?.ToString("dd.MM.yyyy") ?? "Не указана";
            string text =
                $"Фио: {currentUser.FullName}\n" +
                $"Email: {currentUser.Email}\n" +
                $"Тел.: {currentUser.Phone}\n" +
                $"Дата рег.: {registrationDate}\n";
            return text;
        }
        private void lbPs_Click(object sender, EventArgs e)
        {
            this.ClientSize = new Size(400, 420);
            // Создаем панель
            Panel overlayPanel = new Panel
            {
                BackColor = Color.FromArgb(240, 240, 240),
                Dock = DockStyle.Fill,
                Padding = new Padding(0) 
            };

            // Создаем групповую панель для всего контента
            Panel contentPanel = new Panel
            {
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Padding = new Padding(0) 
            };

            // Заголовок
            Label titleLabel = new Label
            {
                Text = "Устройства",
                Font = new System.Drawing.Font("Segoe UI", 14, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.YellowGreen,
                ForeColor = Color.White,
                Padding = new Padding(0) 
            };

            // ListBox для отображения списка
            ListBox listBox = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new System.Drawing.Font("Consolas", 12),
                IntegralHeight = false,
                DrawMode = DrawMode.OwnerDrawVariable,
                BorderStyle = BorderStyle.None, // Убираем рамку
                Margin = new Padding(0) // Убираем отступы
            };

            // Заполняем ListBox
            using (var db = new TehSupportDbContext())
            {
                var userDevices = db.UserDevices
                    .Include(i => i.DeviceProperties)
                    .Include(i => i.DeviceModel)
                        .ThenInclude(i => i.DeviceType)
                    .Include(i => i.WindowsVersion)
                    .Where(i => i.UserId == currentUser.Id)
                    .ToList();
                if(userDevices == null || userDevices.Count == 0)
                {
                    MessageBox.Show($"Устройства не найдено", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                foreach (var device in userDevices)
                {
                    string text = $"Устройство: {device.DeviceName ?? "Без имени"}\n" +
                        $"Тип: {device.DeviceModel.DeviceType.Name}\n" +
                        $"Модель: {device.DeviceModel?.ModelName ?? "—"}\n" +
                        $"Серийный номер: {device.SerialNumber ?? "—"}";

                    if (device.WindowsVersionId != null)
                    {
                        text += $"\nWindows: {device.WindowsVersion.VersionName}";
                    }
                    

                    listBox.Items.Add(text);
                }
            }

            // Настройка отрисовки ListBox (без отступов)
            listBox.DrawItem += (s, e) =>
            {
                e.DrawBackground();
                if (e.Index >= 0)
                {
                    var text = listBox.Items[e.Index].ToString();
                    var lines = text.Split('\n');
                    int y = e.Bounds.Y + 2;

                    foreach (var line in lines)
                    {
                        e.Graphics.DrawString(line, listBox.Font, Brushes.Black, e.Bounds.X + 2, y);
                        y += (int)e.Graphics.MeasureString(line, listBox.Font).Height;
                    }
                }
                e.DrawFocusRectangle();
            };

            listBox.MeasureItem += (s, e) =>
            {
                if (e.Index >= 0)
                {
                    var text = listBox.Items[e.Index].ToString();
                    var lines = text.Split('\n');
                    e.ItemHeight = (lines.Length * (int)listBox.Font.Height) + 4;
                }
            };

            // Добавляем поддержку Ctrl+C для копирования
            listBox.KeyDown += (s, args) =>
            {
                if (args.Control && args.KeyCode == Keys.C)
                {
                    if (listBox.SelectedItem != null)
                    {
                        Clipboard.SetText(listBox.SelectedItem.ToString());
                    }
                    else if (listBox.Items.Count > 0)
                    {
                        // Если ничего не выбрано - копируем всё
                        StringBuilder allText = new StringBuilder();
                        foreach (var item in listBox.Items)
                        {
                            allText.AppendLine(item.ToString());
                            allText.AppendLine(new string('-', 40));
                        }
                        Clipboard.SetText(allText.ToString());
                    }
                }
            };

           

            // Кнопка закрытия
            Button closeButton = new Button
            {
                Text = "Закрыть",
                BackColor = Color.YellowGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(120, 35),
                Dock = DockStyle.Bottom,
                Margin = new Padding(0) 
            };

            closeButton.FlatAppearance.BorderSize = 0;
            closeButton.Click += (s, args) =>
            {
                this.Controls.Remove(overlayPanel);
                ClientSize = new Size(300, 420);
                overlayPanel.Dispose();
            };

            // Собираем всё вместе
            contentPanel.Controls.Add(listBox);
            contentPanel.Controls.Add(titleLabel);
            contentPanel.Controls.Add(closeButton);
            closeButton.BringToFront();

            overlayPanel.Controls.Add(contentPanel);
            this.Controls.Add(overlayPanel);
            overlayPanel.BringToFront();

            // Устанавливаем фокус на listBox для работы с клавиатурой
            listBox.Focus();
        }
        
        
        
    }
}
