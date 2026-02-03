using Application.Services;
using Infrastructure.Data;
using Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ui3.AdminForm
{
    public partial class AddTable : Form
    {
       
        private readonly DiningTableService _tableService;
        public AddTable(DiningTableService diningTableService)
        {
            InitializeComponent();
            _tableService =diningTableService;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            var result = await _tableService.Add(txtNumberTable.Text);
            MessageBox.Show(result.Message);
        }
    }
}
