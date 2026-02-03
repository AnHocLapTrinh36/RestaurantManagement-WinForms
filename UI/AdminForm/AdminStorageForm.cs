using Application.Services;

using Domain.Entities;
using Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ui3.AdminForm
{
    public partial class AdminStorageForm : Form
    {
        //khai bao
        private readonly IngredientService _ingredientService;
        private List<Ingredient> _ingredients;
        private Ingredient _selectedIngredient;
        public AdminStorageForm(IngredientService ingredientService)
        {
            InitializeComponent();
            _ingredientService = ingredientService;
            LoadIngredientList();
            hiddenButton();
        }
        public void hiddenButton()
        {
            txtId.ReadOnly = true;
            btnDelete.Visible = false;
            btnUpdate.Visible = false;
        }
        public async void LoadIngredientList()
        {
            _ingredients =await _ingredientService.GetAll();
            dgvStorage.DataSource = null;
            dgvStorage.DataSource = _ingredients;
            dgvStorage.Columns["Id"].HeaderText = "Mã nguyên liệu";
            dgvStorage.Columns["IngredientName"].HeaderText = "Tên nguyên liệu";
            dgvStorage.Columns["Quantity"].HeaderText = "Số lượng ";
            dgvStorage.Columns["Unit"].HeaderText = "Đơn vị";
            dgvStorage.Columns["MinQuantity"].HeaderText = "Mức cảnh báo";
            //an cac cot khong muon hien thi 
            dgvStorage.Columns["FoodIngredients"].Visible = false;
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Tên nguyên liệu không được để trống ");
                return;
            }
            decimal quantity;
            bool isValid = decimal.TryParse(txtQuantity.Text, out quantity);
            if (isValid == false || quantity <= 0)
            {
                MessageBox.Show("Số lượng không hợp lệ ");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtUnit.Text))
            {
                MessageBox.Show("Đơn vị không hợp lệ ");
                return;
            }
            decimal minQuantity;
            isValid = decimal.TryParse(txtWarning.Text, out minQuantity);
            if (isValid == false || minQuantity <= 0)
            {
                MessageBox.Show("Mức cảnh báo không hợp lệ ");
                return;
            }
            Ingredient ingredient = new Ingredient
            {
                IngredientName = txtName.Text,
                Quantity = quantity,
                Unit = txtUnit.Text,
                MinQuantity = minQuantity,
            };
            var result =await _ingredientService.Add(ingredient);
            MessageBox.Show(result.Message);
            if (result.Success)
            {
                LoadIngredientList();
                ClearForm();
            }
        }
        private void ClearForm()
        {
            txtId.Clear();
            txtName.Clear();
            txtUnit.Clear();
            txtWarning.Clear();
            txtQuantity.Clear();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                $"Bạn có chắc xóa nguyên liệu '{_selectedIngredient.IngredientName}'không?",
                "Xác nhận xóa ", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes)
                return;
            var result =await _ingredientService.Delete(_selectedIngredient.Id);
            MessageBox.Show(result.Message);
            if (result.Success)
            {
                LoadIngredientList();
                ClearForm();
                _selectedIngredient = null;
            }
        }

        private void dgvStorage_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //lay ingredien duoc chon
            _selectedIngredient = _ingredients[e.RowIndex];
            //hien thi thong tin
            txtId.Text = _selectedIngredient.Id.ToString();
            txtName.Text = _selectedIngredient.IngredientName.ToString();
            txtQuantity.Text = _selectedIngredient.Quantity.ToString();
            txtUnit.Text = _selectedIngredient.Unit.ToString();
            txtWarning.Text = _selectedIngredient.MinQuantity.ToString();

            btnUpdate.Visible = true;
            btnDelete.Visible = true;
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedIngredient == null)
            {
                MessageBox.Show("Vui long chon nguyen lieu can cap nhat");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Tên nguyên liệu không được để trống ");
                return;
            }
            decimal quantity;
            bool isValid = decimal.TryParse(txtQuantity.Text, out quantity);
            if (isValid == false || quantity <= 0)
            {
                MessageBox.Show("Số lượng không hợp lệ ");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtUnit.Text))
            {
                MessageBox.Show("Đơn vị không hợp lệ ");
                return;
            }
            decimal minQuantity;
            isValid = decimal.TryParse(txtWarning.Text, out minQuantity);
            if (isValid == false || minQuantity <= 0)
            {
                MessageBox.Show("Mức cảnh báo không hợp lệ ");
                return;
            }
            //cap nhat du lieu
            _selectedIngredient.IngredientName = txtName.Text.Trim();
            _selectedIngredient.Quantity = quantity;
            _selectedIngredient.Unit = txtUnit.Text.Trim();
            _selectedIngredient.MinQuantity = minQuantity;
            var result =await _ingredientService.Update(_selectedIngredient);
            MessageBox.Show(result.Message);
            if (result.Success)
            {
                LoadIngredientList();
                ClearForm();
            }
            btnUpdate.Visible = false;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();
            List<Ingredient> result = new List<Ingredient>();
            foreach (var i in _ingredients)
            {
                if (i.IngredientName.ToLower().Contains(keyword))
                    result.Add(i);
            }
            dgvStorage.DataSource = result;
        }

        private async void btnCheck_Click(object sender, EventArgs e)
        {
            var result =await _ingredientService.CheckQuantityIngredient();
            if (result.Success) { 
                List<Ingredient> ingredients = result.Data as List<Ingredient>;
                //goi service xuat Excel
                var export = new IngredientExportService();
                // ===== Xuất Excel =====
                //mo hop thoai he thong cho phep nguoi dung chon noi luu va dat ten tep
                using (SaveFileDialog excelDialog = new SaveFileDialog())
                {
                    //chi dinh chi cho phep lu voi duoi .xlsx
                    excelDialog.Filter = "Excel (*.xlsx)|*.xlsx";
                    //ten tep
                    excelDialog.FileName = $"Nguyen_lieu_sap_het.xlsx";

                    if (excelDialog.ShowDialog() == DialogResult.OK)
                    {
                        export.ExportToExcel(ingredients, excelDialog.FileName);
                        MessageBox.Show("Xuất Excel thành công!");
                    }
                }
            }
            else
            {
                MessageBox.Show(result.Message);
            }
        }
    }
}
