using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project2_EntityFrameworkDbFirstProduct
{
    public partial class FrmProduct : Form
    {
        public FrmProduct()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        Db2Project20Entities db = new Db2Project20Entities();
        void ProductList()
        {
            dataGridView1.DataSource = db.TblProduct.ToList();

        }
        private void button2_Click(object sender, EventArgs e)
        {
            ProductList();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            TblProduct tblProduct = new TblProduct();
            tblProduct.ProductPrice =decimal.Parse(txtProductPrice.Text);
            tblProduct.ProductStock=int.Parse(txtProductStock.Text);
            tblProduct.ProductName=txtProductName.Text;
            tblProduct.CategoryId=int.Parse(cmbProductCategory.SelectedValue.ToString());
            db.TblProduct.Add(tblProduct);
            db.SaveChanges();
            ProductList();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            var value =db.TblProduct.Find(int.Parse(txtProductId.Text));
            db.TblProduct.Remove(value);
            db.SaveChanges();
            ProductList();

        }

        private void FrmProduct_Load(object sender, EventArgs e)
        {
            var values=db.TblCategory.ToList(); 
            cmbProductCategory.DisplayMember = "CategoryName";
            cmbProductCategory.ValueMember = "CategoryId";
            cmbProductCategory.DataSource = values;

        }

        private void button4_Click(object sender, EventArgs e)
        {
            var value = db.TblProduct.Find(int.Parse(txtProductId.Text));
            value.ProductPrice=decimal.Parse(txtProductPrice.Text);
            value.ProductStock = int.Parse((txtProductStock.Text));
            value.ProductName= txtProductName.Text;
            value.CategoryId=int.Parse(cmbProductCategory.SelectedValue.ToString());

            db.SaveChanges();
            ProductList();

        }

        private void btnProductListWithCategory_Click(object sender, EventArgs e)
        {
            var values = db.TblProduct.Join(db.TblCategory, product => product.CategoryId,category=>category.CategoryId, (product, category) => new
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                txtProductPrice = product.ProductPrice,
                txtProductStock = product.ProductStock,
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
            })
                .ToList();
            dataGridView1.DataSource = values;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var values=db.TblProduct.Where(x=>x.ProductName==txtProductName.Text).ToList();
            dataGridView1.DataSource = values;
        }

        private void cmbProductCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
