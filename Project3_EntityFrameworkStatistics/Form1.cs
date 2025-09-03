using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project3_EntityFrameworkStatistics
{
    public partial class İstatistikler : Form
    {
        public İstatistikler()
        {
            InitializeComponent();
        }
        Db3Project20Entities db=new Db3Project20Entities();

        private void İstatistikler_Load(object sender, EventArgs e)
        {
            //Tolam kategori sayısı 
            int categoryCount = db.TblCategory.Count();
            lblCategoryCount.Text=categoryCount.ToString();

            //Toplam ürün sayısı
            int productCount=db.TblProduct.Count();
            lblProductCount.Text=productCount.ToString();

            //toplam müşteri sayısı 
            int customerCount = db.TblCustomer.Count();
          lblCustomerCount.Text=customerCount.ToString();

            //Toplam sipariş sayısı
            int orderCount = db.TblOrder.Count();
            lblOrderCount.Text=orderCount.ToString();
            // Toplam stok sayısı
            var totalProductStockCount =db.TblProduct.Sum(x=>x.ProductStock);
            lblProductTotalStock.Text=totalProductStockCount.ToString();

            // Ortalama Ürün Fiyatı
            var averageProductPrice =db.TblProduct.Average(x=>x.ProductPrice);
            lblProductAveragePrice.Text = averageProductPrice.ToString() + "  TL";

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }
    }
}
