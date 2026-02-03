
using Application.Services;
using Domain.Entities;

using Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace ui3.AdminForm
{
    public partial class AdminTableForm : Form
    {

        private readonly DiningTableService _tableService;
        private readonly InvoiceService _invoiceService;
        private readonly InvoiceDetailService _invoiceDetailService;
       
        private List<DiningTable> _tables;
        private DiningTable _currentTable;
        public AdminTableForm(DiningTableService diningTableService,InvoiceDetailService invoiceDetailService, InvoiceService invoiceService)
        {
            InitializeComponent();
            _tableService = diningTableService;
            _invoiceService = invoiceService;
            LoadTables();
            btnDelete.Enabled = false;
        }
        private async void LoadTables()
        {
            //.Controls: Là danh sách(tập hợp) tất cả các nút bấm(Button), nhãn(Label), hay hình ảnh(PictureBox) đang nằm bên trong khung chứa đó.
            flowLayoutPanel1.Controls.Clear();
            _tables =await _tableService.GetAll();
            foreach (var table in _tables)
            {
                Panel p = CreateTableItem(table);
                flowLayoutPanel1.Controls.Add(p);
            }
        }
        private Panel CreateTableItem(DiningTable table)
        {
            Panel panel = new Panel();
            panel.Width = 200;
            panel.Height = 100;
            panel.Margin = new Padding(10);
            //(chứa ID, tên bàn, trạng thái...) vào "túi ẩn" của Panel
            panel.Tag = table;
            if (table.IsActive)
                panel.BackColor = Color.LightGreen;
            else
                panel.BackColor = Color.LightCoral;
            Label lb = new Label();
            lb.Text = table.TableName;
            //Tắt chế độ tự động co giãn theo chữ để có thể ép nhãn chiếm toàn bộ diện tích Panel.
            lb.AutoSize = false;
            //Yêu cầu nhãn lb lấp đầy toàn bộ không gian bên trong của panel.
            lb.Dock = DockStyle.Fill;
            //Căn lề chữ vào chính giữa nhãn(cả chiều ngang lẫn chiều dọc) để giao diện trông cân đối.
            lb.TextAlign = ContentAlignment.MiddleCenter;
            //Thêm nhãn vào bên trong Panel. Nếu không có lệnh này, nhãn sẽ không hiển thị trên màn hình.
            panel.Controls.Add(lb);
            //bat su lien click ban
            panel.Click += Table_Click; //(Cấp cha - Parent): Là cái khung lớn bên ngoài.
            lb.Click += Table_Click;//(Cấp con - Child): Là cái nhãn chữ nằm bên trong cái khung đó
            return panel;
        }
        private async void Table_Click(object sender, EventArgs e)
        {
            btnDelete.Enabled = true;
            //Sender Là tham số đại diện cho đối tượng vừa được người dùng tương tác(click vào). Tuy nhiên, sender mặc định có kiểu dữ liệu là object(kiểu chung chung nhất), nên bạn không thể truy cập các thuộc tính như Parent hay Name ngay được.
            //as Control: Đây là lệnh ép kiểu an toàn.Nó chuyển sender về kiểu Control để chương trình hiểu đây là một thành phần giao diện(như Button, Label, Panel...).
            Control ctl = sender as Control;
            //Nó hoạt động theo quy tắc: "Thử lấy chính nó, nếu không được thì lấy cha của nó".
            //ctl as Panel:
            //Nếu người dùng click vào khoảng trống của Panel, ctl chính là Panel đó.
            //ctl.Parent as Panel
            //Nếu người dùng click vào cái Label(nhãn tên bàn) nằm bên trên, thì ctl lúc này là cái Label.-> nên ta phải lấy ra CHA nó(panel)

            Panel panel = ctl as Panel ?? ctl.Parent as Panel;
            if (panel == null) return;
            var table = panel.Tag as DiningTable;
            _currentTable = table;
            if (table == null) return;
            //hien thi ten ban
            txtNumberTable.Text = table.TableName;
            //lay hoa don dang mo cua ban
            var invoices = await _invoiceService.GetAll();
                
            var invoice=invoices.Where(x => x.TableId == table.Id && x.Status == 0).ToList();
            //neu chua co hoa don
            if (invoice.Count == 0)
            {
                dgvOrder.DataSource = null;
                lbPrice.Text = "0 VND";
                return;
            }
            //lay danh sach mon trong hoa don // ta dung selectMany cho đỡ  code vong for 
            var details = invoice.SelectMany(i => i.InvoiceDetails).Where(d => d.Status != 3);
            var view = details.Select(d => new
            {
                FoodName = d.Food.FoodName,
                Quantity = d.Quantity,
                Amount = d.Quantity * d.Price
            }).ToList();
            dgvOrder.DataSource = null;
            dgvOrder.DataSource = view;
            decimal total = details.Sum(d => d.Quantity * d.Price);
            //N0 là 0 chu so 0 sau dau phayr
            lbPrice.Text = total.ToString("N0") + "VND";
           
        }
        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lTable_Click(object sender, EventArgs e)
        {

        }

        private void pTable_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void btnPay_Click(object sender, EventArgs e)
        {
            if (_currentTable == null)
            {
                MessageBox.Show("Vui lòng chọn bàn trước!");
                return;
            }
            var result =await _invoiceService.Pay(_currentTable.Id);
            MessageBox.Show(result.Message);
            if (result.Success)
            {
                var ask = MessageBox.Show("Bạn có muốn xuất hóa đơn ?", "Xuất hóa đơn ", MessageBoxButtons.YesNo);
                if (ask == DialogResult.Yes)
                {
                    //lay danh sach hoa don vua thanh toan
                    List<Invoice> invoices = result.Data as List<Invoice>;
                    if (invoices != null && invoices.Count > 0)
                    {
                        //gom tat ca chi tiet hoa don lai
                        List<InvoiceDetail> allDetails = new List<InvoiceDetail>();
                        foreach (var invoice in invoices)
                        {
                            //AddRange là thêm tất chi tiết hóa đon cua hoa đơn vao 1 luọt. Néu dùng add thì phải dùng them 1 vong for nữa 
                            allDetails.AddRange(invoice.InvoiceDetails);
                        }
                        //goi service xuat file
                        var export = new InvoiceExportService();
                        // ===== Xuất Excel =====
                        //mo hop thoai he thong cho phep nguoi dung chon noi luu va dat ten tep
                        using (SaveFileDialog excelDialog = new SaveFileDialog())
                        {
                            //chi dinh chi cho phep lu voi duoi .xlsx
                            excelDialog.Filter = "Excel (*.xlsx)|*.xlsx";
                            //ten tep
                            excelDialog.FileName = $"HoaDon_{invoices[0].Id}.xlsx";

                            if (excelDialog.ShowDialog() == DialogResult.OK)
                            {
                                export.ExportToExcel(allDetails, invoices[0], excelDialog.FileName);
                                MessageBox.Show("Xuất Excel thành công!");
                            }
                        }

                        // ===== Xuất PDF =====
                        using (SaveFileDialog pdfDialog = new SaveFileDialog())
                        {
                            pdfDialog.Filter = "PDF (*.pdf)|*.pdf";
                            pdfDialog.FileName = $"HoaDon_{invoices[0].Id}.pdf";

                            if (pdfDialog.ShowDialog() == DialogResult.OK)
                            {
                                export.ExportToPdf(allDetails, invoices[0], pdfDialog.FileName);
                                MessageBox.Show("Xuất PDF thành công!");
                            }
                        }
                    }
                }
                dgvOrder.DataSource = null;
                lbPrice.Text = "0 VND";
                txtNumberTable.Text = "Số bàn";
                LoadTables();
            }
        }

        private void dgvOrder_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private async void btnClear_Click(object sender, EventArgs e)
        {
            if (_currentTable == null)
            {
                MessageBox.Show("Vui lòng chọn bàn trước!");
                return;
            }
            var result =await _tableService.ChangeStatus(_currentTable.Id);
            MessageBox.Show(result.Message);
            if (result.Success)
                LoadTables();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (AddTable table = new AddTable(_tableService))
            {
                table.ShowDialog();
            }
            LoadTables();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            var result=await _tableService.Delete(_currentTable.Id);
            MessageBox.Show(result.Message);
            LoadTables();
            btnDelete.Enabled = false;
        }
    }
}
