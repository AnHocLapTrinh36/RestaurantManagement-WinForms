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
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace ui3.AdminForm
{
    public partial class FormAddRecipeIngredient : Form
    {



        private readonly IngredientService _ingredientService;
        private readonly FoodIngredientService _foodIngredientService;
        private int _foodId;
        private List<Ingredient> _ingredients;
        private List<FoodIngredient> _recipe;
        private FoodIngredient _selectedRecipeItem;
        private Ingredient _selectedIngredient;

        public FormAddRecipeIngredient(IngredientService ingredientService,FoodIngredientService foodIngredientService)
        {
            InitializeComponent();
             _ingredientService = ingredientService;
                    _foodIngredientService = foodIngredientService;
        }
        //constructor ta tu tao
        //public FormAddRecipeIngredient(int foodId, IngredientService ingredientService, FoodIngredientService foodIngredientService)
        //{
        //    InitializeComponent();
        //    _foodId = foodId;
       
        //    LoadRecipe();
        //    LoadIngredientList();
        //    hiddenButton();

        //}
        //phuong thuc moi
        public async Task SetFoodId(int foodId)
        {
            _foodId = foodId;
            await LoadRecipe();
            await LoadIngredientList();
            hiddenButton();
        }
        // DataGridView khi  khởi tạo

        //Có thể:

        //Đã auto-generate cột

        //Đã từng có DataSource(design-time hoặc runtime)

        //Đã cache binding

        // WinForms không đảm bảo trạng thái “trống sạch 100%”=> nên set null kể cả vừa mới mở form
        private async Task LoadIngredientList()
        {
            _ingredients =await _ingredientService.GetAll();
            dgvIngredient.DataSource = null;
            dgvIngredient.DataSource = _ingredients;
            dgvIngredient.Columns["Id"].HeaderText = "Mã";
            dgvIngredient.Columns["IngredientName"].HeaderText = "Tên nguyên liệu ";
            dgvIngredient.Columns["Quantity"].Visible = false;
            dgvIngredient.Columns["Unit"].Visible = false;
            dgvIngredient.Columns["MinQuantity"].Visible = false;
            dgvIngredient.Columns["FoodIngredients"].Visible = false;

            btnAddIngridient.Visible= false;
        }
        public async Task LoadRecipe()
        {
            _recipe =await _foodIngredientService.GetByFoodId(_foodId);
            //Select Biến đổi từng phần tử của list cũ sang kiểu mới
            //x =>x đại diện cho mỗi phần tử trong list x chính là FoodIngredient
            //ToList() Select() trả về IEnumerable<RecipeItemVM>,_recipeItems là List<RecipeItemVM>

            //new ở đây là tạo một đối tượng dùng để chứa những cột  IngredientId,  IngredientName,Quantity 
            //new { ... } ở đây không phải là tạo một class đã tồn tại, mà là tạo ra một “đối tượng ẩn danh”
            var view = _recipe.Select(x => new
            {
                TenMon = x.Food?.FoodName??"Không xác định",
                NguyenLieu = x.Ingredient?.IngredientName??"Không xác định",
                SoLuong = x.QuantityUsed
            }).ToList();
            dgvRecipe.DataSource = null;
            dgvRecipe.DataSource = view;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            _selectedRecipeItem = _recipe[e.RowIndex];
            nudQuantity.Value = _selectedRecipeItem.QuantityUsed;
            btnDelete.Visible = true;
            btnUpdate.Visible = true;
            btnAddIngridient.Visible = false;
        }

        private async void btnAddIngridient_Click(object sender, EventArgs e)
        {
            if (dgvIngredient.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu ");
                return;
            }
            //DataBoundItem la là đối tượng dữ liệu gốc được bind vào một dòng (row) của DataGridView / ListBox / ComboBox.
            //cú phap FirstOrDefault() ở trường hợp này khong phải truy vấn dưới db mà là trong ram (mặc dù giống cú pháp) vì _recipeItems là List<RecipeItemVM>
            //còn  _context.RecipeItems.FirstOrDefault(x => x.IngredientId == 1); mơis là truy van db
            var ing = (Ingredient)dgvIngredient.CurrentRow.DataBoundItem;
            //if (_recipe == null) return;
            var exist = _recipe.FirstOrDefault(x => x.IngredientId == ing.Id);
            if (exist == null)
            {
                var result =await _foodIngredientService.AddIngredientToFood(
                    _foodId,
                    _selectedIngredient.Id,
                    1
                    );
                MessageBox.Show(result.Message);
            }
            else
            {
                var result =await _foodIngredientService.UpdateQuantity(
                    _foodId,
                    _selectedIngredient.Id,
                    exist.QuantityUsed + 1
                    );
                MessageBox.Show(result.Message);
            }
            LoadRecipe();
            btnAddIngridient.Visible = false;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (_selectedRecipeItem== null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần cập nhật");
                return;
            }
            decimal input = nudQuantity.Value;
            if (input <= 0)
            {
                MessageBox.Show("Số lượng không hợp lệ ");
                return;
            }
            var result =await _foodIngredientService.UpdateQuantity(
                _foodId,
                _selectedRecipeItem.IngredientId,
                input
                );
            MessageBox.Show(result.Message);
            LoadRecipe();
        }
        private void txtSearchIngredient_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearchIngredient.Text.Trim().ToLower();
            var result = _ingredients.Where(i => i.IngredientName.ToLower().Contains(keyword)).ToList();
            dgvIngredient.DataSource = null;
            dgvIngredient.DataSource = result;
        }

        private void dgvIngredient_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            _selectedIngredient = _ingredients[e.RowIndex];
            btnAddIngridient.Visible = true;
            btnUpdate.Visible = false;
            btnDelete.Visible = false;
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedRecipeItem == null)
            {
                MessageBox.Show("Vui long chon dong can xoa");
                return;
            }
            var confirm = MessageBox.Show(
                "Ban co chac xoa nguyen lieu nay",
                "Xac nhan",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
               );
            if (confirm != DialogResult.Yes) return;
            var result =await _foodIngredientService.RemoveIngredientFromFood(
                _foodId, _selectedRecipeItem.IngredientId);
            MessageBox.Show(result.Message);
            LoadRecipe();
        }
        private void hiddenButton()
        {
            btnAddIngridient.Visible = false;
            btnUpdate.Visible = false;
            btnDelete.Visible = false;
        }
    }
}
