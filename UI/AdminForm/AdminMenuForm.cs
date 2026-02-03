
using Application.Services;
using Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Services;
using System;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;

namespace ui3.AdminForm
{
    public partial class AdminMenuForm : Form
    {
        //khai bao
        private readonly IServiceProvider _serviceProvider;
        private readonly FoodService _foodService;
        private List<Food> _foods;
        private Food _selectedFood;
        private string selectedImagePath = "";
        private string _tempImageSourcePath = null;//duong dan anh goc
        public AdminMenuForm(FoodService foodService,IServiceProvider serviceProvider)
        {
            InitializeComponent();

            //khoi tao service
            _foodService = foodService;
            _serviceProvider = serviceProvider;
            LoadFoodList();
            hiddenButton();
        }
        public void hiddenButton()
        {
            btnAdd.Visible = false;
            btnUpdateChange.Visible = false;
            btnDeleteFood.Visible = false;
 
            btnClearChange.Visible = false;
            txtId.ReadOnly = true;
            btnIngredient.Visible = false;
        }
        public async void LoadFoodList()
        {
            _foods =await _foodService.GetAll();
            dgvListFood.DataSource = null;
            dgvListFood.DataSource = _foods;
            dgvListFood.Columns["Id"].HeaderText = "Mã món";
            dgvListFood.Columns["FoodName"].HeaderText = "Tên món";
            dgvListFood.Columns["Price"].HeaderText = "Giá";
            //ẩn các cột không muốn hiển thị 
            dgvListFood.Columns["ImagePath"].Visible = false;
            dgvListFood.Columns["FoodIngredients"].Visible = false;
            dgvListFood.Columns["InvoiceDetails"].Visible = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnAddFood_Click(object sender, EventArgs e)
        {
            //xoa du lieu trong cac text box 
            txtId.Visible = false;
            txtName.Clear();
            txtPrice.Clear();
            pictureBox1.Image = null;
            //dua con tro chuot ve o nhap ten mon
            txtName.Focus();
            //an nut
            btnAdd.Visible = true;
            btnUpdateChange.Visible = false;
            btnDeleteFood.Visible = false;
 
            btnClearChange.Visible = true;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Tên món không được để trống ");
                return;
            }
            decimal price;
            bool isValid = decimal.TryParse(txtPrice.Text, out price);
            if (isValid == false || price <= 0)
            {
                MessageBox.Show("Giá món không hợp lệ ");
                return;
            }
            string imagePath = null;
            if (!string.IsNullOrEmpty(_tempImageSourcePath))
            {
                //Tạo tên ảnh mới(tránh trùng)
                //Guid.NewGuid() sinh chuỗi ngẫu nhiên duy nhất
                //Path.GetExtension lay duoi file de biet day la loai anh gi (.png, .jpg...)
                string fileName = Guid.NewGuid() + Path.GetExtension(_tempImageSourcePath);
                //Xác định thư mục lưu ảnh
                //Application.StartupPath: thư mục chạy chương trình
                //Combine laf nối chuỗi bừng dấu "/"
                string folder = Path.Combine(System.Windows.Forms.Application.StartupPath, "Images", "Food");
                //Nếu chưa có thư mục → tạo mới
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);
                //Đường dẫn ảnh sau khi copy
                string dest = Path.Combine(folder, fileName);
                //Copy ảnh vào thư mục chương trình
                //source ảnh gốc
                //dest noi luu
                //true cho phep ghi de
                File.Copy(_tempImageSourcePath, dest, true);
                imagePath = fileName;
            }
            //tao object Food moi
            Food food = new Food
            {
                FoodName = txtName.Text.Trim(),
                Price = price,
                ImagePath = imagePath,
                IsAvailable = true
            };
            var result = await _foodService.Add(food);
            MessageBox.Show(result.Message);
            if (result.Success)
            {
          
                LoadFoodList();
                ClearForm();
            }
            btnAdd.Visible = false;
            btnClearChange.Visible = false;
        }
        private void ClearForm()
        {
            txtId.Clear();
            txtName.Clear();
            txtPrice.Clear();
            //Xóa bỏ hình ảnh đang hiển thị trên khung pictureBox1.
            pictureBox1.Image = null;
            //pictureBox1.Tag = null;

            ///sua code first
            _tempImageSourcePath = null;

        }

        private void btnAddImage_Click(object sender, EventArgs e)
        {
            //OpenFileDialog là hộp thoại Windows để chọn file từ máy
            OpenFileDialog ofd = new OpenFileDialog();
            //Chỉ cho chọn file ảnh
            //Image Files Tên hiển thị
            //Image Files Tên hiển thị
            //*.jpg; *.jpeg; *.png  Chỉ cho chọn các file ảnh này
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png";
            //Mở hộp thoại & kiểm tra người dùng có chọn ảnh không
            //Path.GetExtension(source) lấy đuôi file
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                //----gia phong dung dan anh cu neu co----
                pictureBox1.Image?.Dispose();
                pictureBox1.Image = null;
                //---------------------------------------
                //Lấy đường dẫn ảnh gốc
                _tempImageSourcePath = ofd.FileName;
                //hien thi anh 
                pictureBox1.Image = Image.FromFile(_tempImageSourcePath);
            }
        }

        private async void dgvListFood_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            //lay Food dang duoc chon
            if (e.RowIndex < 0)
                return;
            _selectedFood = _foods[e.RowIndex];
            //hien thi thong tin
            txtId.Text = _selectedFood.Id.ToString();
            txtName.Text = _selectedFood.FoodName;
            txtPrice.Text = _selectedFood.Price.ToString();
            chkIsAvailable.Checked = _selectedFood.IsAvailable;
            //xu li hien thi anh
            if (!string.IsNullOrEmpty(_selectedFood.ImagePath))
            {
                string imageFullPath = Path.Combine(
                    System.Windows.Forms.Application.StartupPath,
                    "Images",
                    "Food",
                    _selectedFood.ImagePath
                    );
                if (File.Exists(imageFullPath))
                {
                    pictureBox1.Image = Image.FromFile(imageFullPath);
                }
                else
                {
                    pictureBox1.Image = null;
                }
            }
            else
                pictureBox1.Image = null;
            btnDeleteFood.Visible = true;
            btnUpdateChange.Visible = true;
            btnClearChange.Visible = true;

            btnIngredient.Visible = true;
        }

        private void btnClearChange_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private async void btnDeleteFood_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                $"Bạn có chắc xóa món '{_selectedFood.FoodName}'không?",
                "Xác nhận xóa ",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
                );
            if (confirm != DialogResult.Yes)
                return;
            var result = await _foodService.Delete(_selectedFood.Id);
            MessageBox.Show(result.Message);
            if (result.Success)
            {
                //xoa anh neu co
                if (!string.IsNullOrEmpty(_selectedFood.ImagePath))
                {
                    string imagePath = Path.Combine(
                        System.Windows.Forms.Application.StartupPath,
                        "Images",
                        "Food",
                        _selectedFood.ImagePath
                        );
                    if (File.Exists(imagePath))
                    {
                        //dong file anh, giai phong tai nguyen cho he dieu hanhf, vi pictureBox1.Image = Image.FromFile(path); se khoa file anh va khong cho xoa hay ghi de file anh

                        pictureBox1.Image.Dispose();
                        pictureBox1.Image = null;
                        File.Delete(imagePath);
                    }
                }
                LoadFoodList();
                ClearForm();
                _selectedFood = null;
            }
        }

        private void txtFindFood_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtFindFood.Text.Trim().ToLower();
            // cu phap nay là LINQ – dạng Method Syntax. Nó hơi giống cú pháp ở service nhung khac han ban chat. Cai nay no chay trong ram, con service chay trong sql server
            //tuong duong 
            //List<Food> result = new List<Food>();
            //foreach (var f in _foods)
            //{
            //    if (f.FoodName.ToLower().Contains(keyword))
            //    {
            //        result.Add(f);
            //    }
            //}
            var result = _foods.
                Where(f => f.FoodName.ToLower().Contains(keyword))
                .ToList();
            dgvListFood.DataSource = result;
        }

        private async void btnUpdateChange_Click(object sender, EventArgs e)
        {
            //thuc ra khong can lenh nay vi chon row moi hien thi nut cap nhat, nhung kiem tra cho day du
            if (_selectedFood == null)
            {
                MessageBox.Show("Vui lòng chọn món cần cập nhật ");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Tên món không được để trống ");
                return;
            }
            decimal price;
            bool isValid = decimal.TryParse(txtPrice.Text, out price);
            if (isValid == false || price <= 0)
            {
                MessageBox.Show("Giá món không hợp lệ ");
                return;
            }
            //cap nhat du lieu
            _selectedFood.FoodName = txtName.Text.Trim();
            _selectedFood.Price = price;
            _selectedFood.IsAvailable = chkIsAvailable.Checked;
            string imagePath = null;
            if (!string.IsNullOrEmpty(_tempImageSourcePath))
            {//xoa anh cu neu co
                if (!string.IsNullOrEmpty(_selectedFood.ImagePath))
                {
                    string oldImage = Path.Combine(
                        System.Windows.Forms.Application.StartupPath,
                        "Images",
                        "Food",
                        _selectedFood.ImagePath
                        );
                    if (File.Exists(oldImage))
                    {
                        
                        File.Delete(oldImage);

                    }
                }
                //Tạo tên ảnh mới(tránh trùng)
                //Guid.NewGuid() sinh chuỗi ngẫu nhiên duy nhất
                //Path.GetExtension lay duoi file de biet day la loai anh gi (.png, .jpg...)
                string fileName = Guid.NewGuid() + Path.GetExtension(_tempImageSourcePath);
                //Xác định thư mục lưu ảnh
                //Application.StartupPath: thư mục chạy chương trình
                //Combine laf nối chuỗi bừng dấu "/"
                string folder = Path.Combine(System.Windows.Forms.Application.StartupPath, "Images", "Food");
                //Nếu chưa có thư mục → tạo mới
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);
                //Đường dẫn ảnh sau khi copy
                string dest = Path.Combine(folder, fileName);
                //Copy ảnh vào thư mục chương trình
                //source ảnh gốc
                //dest noi luu
                //true cho phep ghi de
                File.Copy(_tempImageSourcePath, dest, true);
                imagePath = fileName;
                _selectedFood.ImagePath = fileName;
            }
            var result =await _foodService.Update(_selectedFood);
            MessageBox.Show(result.Message);
            if (result.Success)
            {
                LoadFoodList();
                ClearForm();
                _selectedFood = null;
            }
            btnAdd.Visible = false;
            btnClearChange.Visible = false;
        }

        private void btnIngredient_Click(object sender, EventArgs e)
        {
            int foodId =(int) _selectedFood.Id;
            //using khi ta dong form thi tu gia phong bo nho, vi khi dong form maf khoong dung ussing thi bo nho chua duoc giai phong hoan toan
            //using (FormAddRecipeIngredient fari = new FormAddRecipeIngredient(foodId))
            //{

            //    fari.ShowDialog();
            //}
            var form = _serviceProvider.GetRequiredService<FormAddRecipeIngredient>();
            form.SetFoodId(foodId);
            form.ShowDialog();

        }
        //ham giai phong vung nho anh truoc khi cap nhat hoac xoa
       
    }
}
