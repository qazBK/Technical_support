using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Dynamic;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace teh_support
{
    public partial class FormTasks : Form
    {
        private User currentUser;
        private bool isGuest;
        private List<ServiceRequest> allTasks; // Кэш всех задач
        public FormTasks(User user, bool goest)
        {



            InitializeComponent();
            currentUser = user;
            isGuest = goest;

            

            /* if (currentUser == null)
             {
                 lbName.Text = "Гость";

             }
             else
             {
                 lbName.Text = user.FullName;

             }*/
            /*var ColPhoto = new DataGridViewImageColumn();
            ColPhoto.Name = "ColPhoto";
            ColPhoto.ImageLayout = DataGridViewImageCellLayout.Zoom;
            ColPhoto.Width = 200;
            ColPhoto.FillWeight = 30;*/



            var ColInfo = new DataGridViewTextBoxColumn();
            ColInfo.Name = "ColInfo";
            ColInfo.HeaderText = "Проблема";
            ColInfo.FillWeight = 40;
            ColInfo.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            ColInfo.ReadOnly = true;

            var Colprioritet = new DataGridViewTextBoxColumn();
            Colprioritet.Name = "Colprioritet";
            Colprioritet.HeaderText = "Приоритет";
            Colprioritet.FillWeight = 20;
            Colprioritet.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            Colprioritet.ReadOnly = true;


            var Colnumber = new DataGridViewTextBoxColumn();
            Colnumber.Name = "Colnumber";
            Colnumber.HeaderText = "№";
            Colnumber.FillWeight = 20;
            Colnumber.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            Colnumber.ReadOnly = true;

            var ColStatus = new DataGridViewTextBoxColumn();
            ColStatus.HeaderText = "Статус";
            ColStatus.Name = "ColStatus";
            ColStatus.FillWeight = 10;
            ColStatus.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            ColStatus.ReadOnly = true;


            var ColTayp = new DataGridViewTextBoxColumn();
            ColTayp.HeaderText = "Тип";
            ColTayp.Name = "ColTayp";
            ColTayp.FillWeight = 10;
            ColTayp.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            ColTayp.ReadOnly = true;

            var ColDate = new DataGridViewTextBoxColumn();
            ColDate.HeaderText = "Желаймая дата";
            ColDate.Name = "ColDate";
            ColDate.FillWeight = 10;
            ColDate.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            ColDate.ReadOnly = true;


            DgvListTasc.Columns.AddRange(
                Colnumber, Colprioritet, ColStatus, ColTayp, ColInfo, ColDate
                );



            LoadTasks();
        }



        private void LoadTasks()
        {
            try
            {

                using (var db = new TehSupportDbContext())
                {

                    var query = db.ServiceRequests
                        .Include(i => i.User).ThenInclude(i => i.Role)
                        .Include(i => i.RequestComments)
                        .Include(i => i.RequestAssignments)
                        .Include(i => i.Device)
                        .Include(i => i.ServiceType)
                        .Include(i => i.Status)
                        .Include(i => i.Priority)
                        .Include(i => i.Device)
                        .ThenInclude(i => i.DeviceProperties)
                        .Include(i => i.Device).ThenInclude(i => i.DeviceModel)
                        .ThenInclude(i => i.DeviceType)
                    .Include(i => i.Device).ThenInclude(i => i.WindowsVersion)
                        .Include(i => i.RequestAssignments)
                            .ThenInclude(ra => ra.Engineer)
                        .AsQueryable();

                    if (isGuest)
                    {
                        currentUser = db.Users
                    .Include(u => u.Role)
                    .FirstOrDefault(u => u.Role.Name == "Администратор");
                    }
                    else if (currentUser.Role.Name == "Администратор")
                    {
                        MessageBox.Show($"Администратор", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else if (currentUser.Role.Name == "Инженер")
                    {

                        int engineerId = currentUser.Id;
                        query = query.Where(sr => sr.RequestAssignments
                            .Any(ra => ra.Engineer.Id == engineerId));

                        var ColCheck = new DataGridViewCheckBoxColumn();
                        ColCheck.Name = "ColCheck";
                        ColCheck.HeaderText = "x";
                        ColCheck.FillWeight = 5;
                        ColCheck.Width = 50;
                        ColCheck.ReadOnly = false; // Можно редактировать
                        ColCheck.TrueValue = true;  // Значение для true
                        ColCheck.FalseValue = false; // Значение для false
                        DgvListTasc.Columns.Insert(0, ColCheck);

                    }
                    else if (currentUser.Role.Name == "Клиент")
                    {

                        int id = currentUser.Id;
                        query = query.Where(q => q.UserId == id);

                    }

                    allTasks = query.ToList();





                    var arrComboBox = allTasks
                    .Where(r => r.ServiceType != null)           // убираем null
                    .Select(r => r.ServiceType.Name)              // выбираем название
                    .Distinct()                                   // оставляем уникальные
                    .ToList();
                    loadComboBox(comboBoxTayp, arrComboBox);

                    arrComboBox = allTasks
                   .Where(r => r.Priority != null)
                   .Select(r => r.Priority.Name)
                   .Distinct()
                   .ToList();
                    loadComboBox(comboBoxPrioritet, arrComboBox);

                    arrComboBox = allTasks
                   .Where(r => r.Status != null)
                   .Select(r => r.Status.Name)
                   .Distinct()
                   .ToList();
                    loadComboBox(comboBoxStatus, arrComboBox);

                    UpdateDataGridView(allTasks);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void UpdateDataGridView(List<ServiceRequest> tasks)
        {


            ////-----------
            DgvListTasc.SuspendLayout();
            DgvListTasc.Rows.Clear();
            String role = currentUser.Role.Name;

            foreach (var task in tasks)
            {
                int rowIndex = DgvListTasc.Rows.Add();
                var row = DgvListTasc.Rows[rowIndex];
                string status = task.Status?.Name;

                row.Cells["Colnumber"].Value = task.RequestNumber;

                row.Cells["Colprioritet"].Value = task.Priority.Name;
                row.Cells["ColStatus"].Value = status;
                row.Cells["ColTayp"].Value = task.ServiceType?.Name;
                row.Cells["ColInfo"].Value = task.Subject;
                row.Cells["ColDate"].Value = task.DesiredCompletionDate?.ToString("dd.MM.yyyy");

                

                if (role == "Инженер")
                {



                    if (status == "В работе")
                    {
                        row.Cells["ColCheck"].Value = true;
                        row.DefaultCellStyle.BackColor = Color.LightYellow;

                    }
                    else if (status == "Выполнена")
                    {
                        row.Cells["ColCheck"].Value = true;
                        row.Cells["ColCheck"].ReadOnly = true;
                        row.DefaultCellStyle.BackColor = Color.LightGreen;

                    }


                }
            }




            DgvListTasc.ResumeLayout();

            // Обновляем информацию о количестве записей
            //labelCount.Text = $"Найдено: {tasks.Count} из {_allTasks?.Count ?? 0}";
        }
        private void DgvListTasc_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Проверяем, что клик не по заголовку
            if (e.RowIndex >= 0)
            {
                // Получаем выбранную строку
                DataGridViewRow row = DgvListTasc.Rows[e.RowIndex];

                // Получаем данные из строки
                string requestNumber = row.Cells["Colnumber"].Value?.ToString();
                string status = row.Cells["ColStatus"].Value?.ToString();

                MessageBox.Show($"Выбрана заявка №{requestNumber}\nСтатус: {status}",
                    "Двойной клик", MessageBoxButtons.OK, MessageBoxIcon.Information);


                ServiceRequest selectedTask = allTasks.FirstOrDefault(t => t.RequestNumber == requestNumber);

                if (selectedTask == null)
                {
                    MessageBox.Show($"Заявка №{requestNumber} не найдена", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Создаём форму для редактирования/просмотра
                FormTask editForm = new FormTask(currentUser, selectedTask);

                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show($"++", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }


            }
        }


        private void loadComboBox(ComboBox comboBox, List<string> arr)
        {
            arr.Insert(0, "все");
            comboBox.Items.Clear();
            comboBox.Items.AddRange(arr.ToArray());
        }


        private void BtExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }



        private void comboBoxTayp_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox currentComboBox = sender as ComboBox;
            MessageBox.Show(currentComboBox.Text, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

            if (allTasks == null) return;

            // Применяем фильтры к кэшированным данным
            var filteredTasks = allTasks.AsEnumerable();

            // Фильтр по типу услуги
            if (!string.IsNullOrEmpty(comboBoxTayp.Text) && comboBoxTayp.SelectedIndex != -1
               && comboBoxTayp.Text != "все")
            {
                string selectedType = comboBoxTayp.Text;
                filteredTasks = filteredTasks.Where(r => r.ServiceType?.Name == selectedType && comboBoxTayp.Text != "все");
            }

            // Фильтр по статусу
            if (!string.IsNullOrEmpty(comboBoxStatus.Text) && comboBoxStatus.SelectedIndex != -1 && comboBoxStatus.Text != "все")
            {
                string selectedStatus = comboBoxStatus.Text;
                filteredTasks = filteredTasks.Where(r => r.Status?.Name == selectedStatus);
            }

            // Фильтр по приоритету
            if (!string.IsNullOrEmpty(comboBoxPrioritet.Text) && comboBoxPrioritet.SelectedIndex != -1 && comboBoxPrioritet.Text != "все")
            {
                string selectedPriority = comboBoxPrioritet.Text;
                filteredTasks = filteredTasks.Where(r => r.Priority?.Name == selectedPriority);
            }

            // Обновляем DataGridView
            UpdateDataGridView(filteredTasks.ToList());

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormUserInfo editForm = new FormUserInfo(currentUser);

            editForm.ShowDialog();
        }
    }
}
