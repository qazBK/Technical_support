/////////////////////////////////////////////////////////////////// код формы

using Microsoft.EntityFrameworkCore;
using System;
using System.Drawing;
using System.Windows.Forms;
using teh_support.Properties;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace teh_support
{
    public partial class FormTask : Form
    {
        private User currentUser;
        private ServiceRequest currentRequest;

        public FormTask(User user, ServiceRequest request)
        {
            InitializeComponent();
            currentUser = user;
            currentRequest = request;


            loadInfo(request);

            loadReport(request);
        }

        private void loadReport(ServiceRequest request)
        {
            var assignment = request.RequestAssignments
                .FirstOrDefault(ra => ra.RequestId == request.Id);

            if (assignment != null)
            {
                if (assignment.FinishedAt != null)
                {


                    Label lbReport = new Label();
                    lbReport.Text = assignment.AssignmentNote;
                    lbReport.Font = new Font("Times New Roman", 10F);
                    lbReport.AutoSize = true;

                    lbReport.Location = richTextBox1.Location;
                    richTextBox1.Visible = false;
                    buttonPerform.Visible = false;
                    panel3.Controls.Add(lbReport);

                }
            }
        }

        private Image LoadImage(string img)
        {
            try
            {
                object obj = Resources.ResourceManager.GetObject(img);
                if (obj is Image i)
                    return i;
            }
            catch { }
            return null;
        }

        private void loadInfo(ServiceRequest request)
        {
            // 1. Название задачи
            lbTaskName.Text = request.Subject;

            // 2. Пользователь
            lbUser.Text = "Пользователь:";
            linkLbUser.Text = request.User.Username;

            // 3. Описание
            string descriptionText = "Описание:\n" + request.Description;
            if (request.IsOtherIssue == true)
            {
                descriptionText += "\n" + request.OtherIssueText;
            }
            lbDescription.Text = descriptionText;

            // Вычисляем высоту описания
            using (Graphics g = lbDescription.CreateGraphics())
            {
                SizeF textSize = g.MeasureString(descriptionText, lbDescription.Font, lbDescription.Width - 20);
                lbDescription.Height = (int)textSize.Height + 20;
            }

            // 4. Изображение
            loadFile(request.AttachmentFilename);

            // 5. Статистика - в столбик как было у вас
            lbStat.Text = loadStatTask(request);
            lbStatPC.Text = loadStatTaskPC(request);
            lbStatPC.AutoSize = true;
            lbStat.Height = lbStatPC.Height;
            lbStat.Width = lbStatPC.Width;



            // Высота FlowLayoutPanel
            flowLayoutPanelStat.AutoSize = true;

            LoadComments(request.RequestComments);


            // 6. Обновляем расположение всех элементов
            UpdateLayout();

            // Подписываемся на изменение размера окна
            this.Resize += (s, e) => UpdateLayout();
            mainPanel.Resize += (s, e) => UpdateLayout();
        }


        private void LoadComments(ICollection<RequestComment> requestComments)
        {
            // Очищаем старые комментарии (оставляем только заголовок)
            while (flowLayoutPanelComments.Controls.Count > 1)
            {
                flowLayoutPanelComments.Controls.RemoveAt(1);
            }

            if (requestComments == null || requestComments.Count == 0)
            {
                // Если нет комментариев - скрываем панель
                flowLayoutPanelComments.Visible = false;
                return;
            }

            flowLayoutPanelComments.Visible = true;

            foreach (var comment in requestComments)
            {
                // Создаём панель для одного комментария
                Panel commentPanel = new Panel();
                commentPanel.BackColor = Color.White;
                commentPanel.BorderStyle = BorderStyle.FixedSingle;
                commentPanel.Margin = new Padding(0, 0, 0, 10);
                commentPanel.Padding = new Padding(5);
                commentPanel.Width = flowLayoutPanelComments.Width - 25;
                commentPanel.AutoSize = true;
                commentPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;

                // Имя пользователя (ссылка)
                LinkLabel linkUserName = new LinkLabel();
                linkUserName.Text = comment.User.FullName ?? comment.User.Username;
                linkUserName.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
                linkUserName.AutoSize = true;
                linkUserName.Location = new Point(5, 5);
                linkUserName.Tag = comment.User; // Сохраняем пользователя в Tag
                linkUserName.LinkClicked += (s, e) =>
                {
                    FormUserInfo userInfo = new FormUserInfo((User)linkUserName.Tag);
                    userInfo.ShowDialog();
                };

                // Текст комментария
                Label lblCommentText = new Label();
                lblCommentText.Text = comment.CommentText;
                lblCommentText.Font = new Font("Times New Roman", 10F);
                lblCommentText.AutoSize = true;
                lblCommentText.Location = new Point(5, 30);
                lblCommentText.MaximumSize = new Size(flowLayoutPanelComments.Width - 40, 0);

                // Дата
                Label lblDate = new Label();
                lblDate.Text = comment.CreatedAt?.ToString("dd.MM.yyyy HH:mm") ?? "Дата не указана";
                lblDate.Font = new Font("Times New Roman", 9F);
                lblDate.ForeColor = Color.Gray;
                lblDate.AutoSize = true;
                lblDate.Location = new Point(5, 55);

                // Добавляем элементы в панель комментария
                commentPanel.Controls.Add(linkUserName);
                commentPanel.Controls.Add(lblCommentText);
                commentPanel.Controls.Add(lblDate);

                // Добавляем панель в FlowLayoutPanel
                flowLayoutPanelComments.Controls.Add(commentPanel);
            }
        }
        private void UpdateLayout()
        {
            int currentY = 15;
            int panelWidth = mainPanel.Width - 30;

            // Заголовок
            lbTaskName.Location = new Point(15, currentY);
            lbTaskName.Width = panelWidth;
            currentY += lbTaskName.Height + 10;

            // Пользователь
            lbUser.Location = new Point(15, currentY);
            linkLbUser.Location = new Point(lbUser.Right + 5, currentY);
            currentY += Math.Max(lbUser.Height, linkLbUser.Height) + 10;

            // Описание
            lbDescription.Location = new Point(15, currentY);
            lbDescription.Width = panelWidth;
            currentY += lbDescription.Height + 10;

            // Изображение
            if (image.Visible && image.Image != null)
            {
                image.Location = new Point(15, currentY);
                currentY += image.Height + 10;
            }

            // Статистика (две колонки рядом)
            flowLayoutPanelStat.Location = new Point(15, currentY);
            flowLayoutPanelStat.Width = panelWidth;
            flowLayoutPanelStat.Height = Math.Max(lbStat.Height, lbStatPC.Height) + 10;
            currentY += flowLayoutPanelStat.Height + 10;

            // Панель отчета
            panel3.Location = new Point(15, currentY);
            panel3.Width = panelWidth;
            currentY += panel3.Height + 20;

            // Устанавливаем минимальную высоту для прокрутки
            mainPanel.AutoScrollMinSize = new Size(0, currentY);
        }

        private void loadFile(string? File)
        {
            if (!string.IsNullOrEmpty(File))
            {
                string ext = Path.GetExtension(File)?.TrimStart('.').ToLower();

                if (ext == "jpg" || ext == "jpeg" || ext == "png")
                {
                    Image loadedImage = LoadImage(File);
                    if (loadedImage != null)
                    {
                        image.Image = loadedImage;
                        image.SizeMode = PictureBoxSizeMode.Zoom;

                        // Ограничиваем размер изображения
                        int maxWidth = mainPanel.Width - 50;
                        int maxHeight = 200;

                        image.SizeMode = PictureBoxSizeMode.AutoSize;
                        image.Visible = true;
                        return;
                    }
                }
            }
            image.Visible = false;
        }

        private string loadStatTaskPC(ServiceRequest request)
        {
            string device = $"Устройство: {request.Device.DeviceName ?? "Без имени"}\n" +
                           $"Тип: {request.Device.DeviceModel.DeviceType.Name}\n" +
                           $"Модель: {request.Device.DeviceModel?.ModelName ?? "—"}\n" +
                           $"Серийный номер: {request.Device.SerialNumber ?? "—"}";

            if (request.Device.WindowsVersionId != null)
            {
                device += $"\nWindows: {request.Device.WindowsVersion.VersionName}";
            }
            return device;
        }

        private string loadStatTask(ServiceRequest request)
        {
            string info = $"Приоритет: {request.Priority.Name}\n" +
                         $"Статус: {request.Status.Name}\n" +
                         $"Тип услуги: {request.ServiceType.Name}";
            return info;
        }

        private void linkLbUser_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormUserInfo editForm = new FormUserInfo(currentRequest.User);
            editForm.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormUserInfo editForm = new FormUserInfo(currentUser);
            editForm.ShowDialog();
        }

        private void btExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonPerform_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(richTextBox1.Text)) {
                MessageBox.Show("Заполните Отчёт", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show($"{richTextBox1.Text}", "333", MessageBoxButtons.OK, MessageBoxIcon.Information);


           


            var assignment = currentRequest.RequestAssignments
                .FirstOrDefault(ra => ra.RequestId == currentRequest.Id);

            if (assignment != null)
            {
                assignment.AssignmentNote = "Обновленная заметка";
                assignment.FinishedAt = DateTime.Now;
                assignment.IsCurrent = false;

                await db.SaveChangesAsync();
            }


            return;
        }
    }
}
