using Application.DTOs;
using Application.Services;
using Domain.Entities;
using DTO;
using Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ui3
{
    public partial class MenuForm : Form
    {

        private readonly FoodService _foodService;
        private readonly DiningTableService _tableService;
        private List<Food> _foods = new List<Food>();//danh sach goc
        private List<CartItem> _cart = new List<CartItem>();
        private List<Food> _filteredFoods;//danh sach dang hien thi
        private List<DiningTable> _tables;
        private int _selectTableId = -1;
        private readonly InvoiceService _invoiceService;
        public MenuForm(FoodService food,DiningTableService diningTableService,InvoiceService invoiceService)
        {
            InitializeComponent();
            _foodService = food;
            _tableService = diningTableService;
            _invoiceService = invoiceService;
       
            this.Load += MenuForm_Load;
        }
        private async void MenuForm_Load(object sender, EventArgs e)
        {

            await LoadFoods1();
            _filteredFoods = _foods;
            InitArrange();
            LoadFoods(_foods);
            await LoadTable();
            //MessageBox.Show("Toi da toi day ");
        }
        private async Task LoadFoods1()
        {
            //MessageBox.Show("Toi da toi day 0");
            _foods = await _foodService.GetAll();
            //MessageBox.Show("toi da toi day 1");
         
        }
        private async Task LoadTable()
        {
            //_tables = _tableService.GetAll().Where(t => t.IsActive).ToList();
            var tabless = await _tableService.GetAll();
            _tables = tabless.ToList();
            cbTables.DisplayMember = "TableName";//hien thi ra combobox
            cbTables.ValueMember = "Id";//gia tri that
            cbTables.DataSource = _tables;
            cbTables.SelectedIndex = -1;//chua chon gi


        }
        private void InitArrange()
        {
            cbArranges.Items.Add("Mặc định");//0
            cbArranges.Items.Add("Giá tăng dần");//1
            cbArranges.Items.Add("Giá giảm dần");//2
            cbArranges.SelectedIndex = 0;//mawc dinh chọn  "Mặc đinh"
        }
        private void LoadFoods(List<Food> foods)
        {

            flowLayoutPanel1.Controls.Clear();
            foreach (var f in foods)
            {
                flowLayoutPanel1.Controls.Add(CreateFoodItem(f));
            }
        }
        //control là một thành phần giao diện người dùng cơ bản mà bạn có thể nhìn thấy và tương tác được trên màn hình.
        private Control CreateFoodItem(Food food)
        {
            Panel p = new Panel
            {
                Width = 170,
                Height = 200,
                BorderStyle = BorderStyle.FixedSingle,
            };
            PictureBox pic = new PictureBox
            {
                Width = 160,
                Height = 100,
                Top = 5,
                Left = 5,
                SizeMode = PictureBoxSizeMode.StretchImage,
            };
            if (!string.IsNullOrEmpty(food.ImagePath))
            {
                string fullPath = Path.Combine(
                    System.Windows.Forms.Application.StartupPath,
                    "Images",
                    "Food",
                    food.ImagePath
                    );
                if (File.Exists(fullPath))
                {
                    pic.Image = Image.FromFile(fullPath);
                }

            }
            Label lbName = new Label
            {
                Text = food.FoodName,
                Top = 110,
                Left = 5,
                Width = 160
            };
            Label lbPrice = new Label
            {
                Text = $"{food.Price:N0} VND",
                Top = 135,
                Left = 5,
                Width = 160
            };
            Button btnAdd = new Button
            {
                Text = "Đặt",
                Top = 160,
                Left = 5,
                Size = new Size(160, 40)
            };
            btnAdd.Click += (s, e) => AddToCart(food);
            p.Controls.Add(pic);
            p.Controls.Add(lbName);
            p.Controls.Add(lbPrice);
            p.Controls.Add(btnAdd);
            return p;
        }
        private void AddToCart(Food food)
        {
            var exist = _cart.SingleOrDefault(x => x.FoodId == food.Id);
            if (exist != null)
                //thay doir exist thi _cart cung duoc cap nhat vi dang giu tham chieu
                exist.Quantity++;
            else
            {
                _cart.Add(new CartItem
                {
                    FoodId = food.Id,
                    FoodName = food.FoodName,
                    Price = food.Price,
                    Quantity = 1
                });
            }
            dgvInvoiceDetail.DataSource = null;
            dgvInvoiceDetail.DataSource = _cart;
            UpdateTotal();

        }
        private void UpdateTotal()
        {
            decimal total = _cart.Sum(x => x.Price * x.Quantity);
            lbTotalPrice.Text = $"{total:N0} VND";
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();
            _filteredFoods = _foods.Where(f => f.FoodName.ToLower().Contains(keyword)).ToList();
            ApplySort();
        }
        private void ApplySort()
        {
            List<Food> list = _filteredFoods;
            switch (cbArranges.SelectedIndex)
            {
                case 0:
                    list = _filteredFoods.ToList(); break;
                case 1:
                    list = _filteredFoods.OrderBy(x => x.Price).ToList();
                    break;
                case 2:
                    list = _filteredFoods.OrderByDescending(x => x.Price).ToList(); break;
            }
            LoadFoods(list);
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (cbTables.SelectedIndex == -1)
            {
                MessageBox.Show("Vui long chon ban");
                return;
            }
            if (_cart.Count == 0)
            {
                MessageBox.Show("Chua co mon nao");
                return;
            }
            var dto = new CreateInvoiceDto
            {
                TableId = Convert.ToInt16(cbTables.SelectedValue),
                EmployeeId = AppSession.CurrentUser.Id,
                Items = _cart.Select(x => new CreateInvoiceItemDto
                {
                    FoodId = x.FoodId,
                    Quantity = x.Quantity,
                    Price = x.Price,
                }).ToList()
            };

            var result =await _invoiceService.CreateInvoice(dto);
            MessageBox.Show(result.Message);
            if (result.Success)
            {
                _cart.Clear();
                dgvInvoiceDetail.DataSource = null;
                UpdateTotal();
            }
            _selectTableId = -1;
        }
        class CartItem
        {
            public int FoodId { get; set; }
            public string FoodName { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
        }

        private void cbArranges_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplySort();
        }

        private void cbTables_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cbTables.SelectedIndex == -1)
            //    return;
            //_selectTableId = (int)cbTables.SelectedValue;
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

      

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0) return;
            var confirm = MessageBox.Show(
                "Bạn có chắc muốn xóa tất cả món trong hóa đơn ", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question
                );
            if (confirm != DialogResult.Yes)
                return;
            _cart.Clear();
            dgvInvoiceDetail.DataSource= null;
            UpdateTotal();
        }
    }
}
//tao invoice và invoiceDetail y tuong tao mot doi tuong trung gian de gui data45