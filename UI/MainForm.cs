using DTO;
using Microsoft.Data.SqlClient.DataClassification;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace ui3
{
    public partial class MainForm : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private Form currentFormChild;
        public MainForm(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
        }
      
        private void OpenChildForm(Form childForm)
        {
            //neu currentFormChild da khoi tao thi dong no lai
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
            currentFormChild = childForm;
            //childForm.TopLevel = false; nghia là form này không phai là form cap cao nhat(top - level window) nua, mà se đưuc coi như mot control con bên trong form cha.
            childForm.TopLevel = false;
            //4:42 đây chi là css tăt cai khung
            childForm.FormBorderStyle = FormBorderStyle.None;
            //-Form con se chiem toàn bo dien tích cua container(? đây là panelBody).
            childForm.Dock = DockStyle.Fill;
            //-Thêm form con vào danh sách control con cua panelBody, đe nó hien the bên trong panel.
            panelBody.Controls.Add(childForm);
            //-Gán form con vào thuoc tính Tag cua panel.Tag là mot property kieu object dùng đe lưu de lieu tùy ?(? đây lưu tham chieu đen form con).
            panelBody.Tag = childForm;
            //-Đưa form con lên trưoc cùng trong panel, đam bao nó không bi che boi các control khác.
            childForm.BringToFront();
            //Hien thi form con(render ra giao dien).
            childForm.Show();
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        //logo click
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
            label1.Text = "Home";
        }
        //form menu
        private void btnMenu_Click(object sender, EventArgs e)
        {
            //OpenChildForm(new MenuForm());
            //label1.Text = btnMenu.Text;
            var form = _serviceProvider.GetRequiredService<MenuForm>();
            OpenChildForm(form);
            label1.Text=btnMenu.Text;
        }
        //form ban
        private void btnTable_Click(object sender, EventArgs e)
        {
            var form=_serviceProvider.GetRequiredService<TableForm>();
            OpenChildForm(form);
            label1.Text = btnTable.Text;
        }
        //form bep
        private void btnKitchen_Click(object sender, EventArgs e)
        {
            var form = _serviceProvider.GetService<KitchenForm>();
            OpenChildForm(form);
            label1.Text = btnKitchen.Text;
        }

        private void panelBody_Paint(object sender, PaintEventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
