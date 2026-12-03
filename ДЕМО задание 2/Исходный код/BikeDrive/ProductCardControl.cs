using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BikeDrive
{
    public partial class ProductCardControl : UserControl
    {
        private static readonly ToolTip FullTextToolTip = new ToolTip();
        public ProductItem Product { get; private set; }
        public ProductCardControl()
        {
            InitializeComponent();
        }
        public ProductCardControl(ProductItem product) : this()
        {
            Product = product;
            Disposed += ProductCardControl_Disposed;
            ShowProduct();
        }
        public void EnableClick(Action<ProductItem> clickHandler)
        {
            HookClick(this, clickHandler);
        }
        private void HookClick(Control control, Action<ProductItem> clickHandler)
        {
            control.Cursor = Cursors.Hand;
            control.Click += (sender, e) => clickHandler(Product);
            foreach (Control child in control.Controls)
            {
                HookClick(child, clickHandler);
            }
        }
        private void ShowProduct()
        {
            Color background = GetBackgroundColor(Product);
            BackColor = background;
            ForeColor = background == AppStyle.DiscountBackground ? Color.White : Color.Black;
            Font = AppStyle.MainFont;
            photoBox.Image = ImageHelper.LoadProductImage(Product.Photo);
            titleLabel.Font = AppStyle.CardTitleFont;
            titleLabel.Text = Product.Category + " | " + Product.Title;
            descriptionLabel.Text = "Описание товара: " + ToOneLine(Product.Description);
            manufacturerLabel.Text = "Производитель: " + Product.Manufacturer;
            supplierLabel.Text = "Поставщик: " + Product.Supplier;
            unitLabel.Text = "Единица измерения: " + Product.Unit;
            stockLabel.Text = "Количество на складе: " + Product.StockQuantity;
            FullTextToolTip.SetToolTip(titleLabel, titleLabel.Text);
            FullTextToolTip.SetToolTip(descriptionLabel, Product.Description);

            ShowPrice();
            ShowDiscount();
        }
        private static Color GetBackgroundColor(ProductItem product)
        {
            if (product.StockQuantity == 0)
            {
                return AppStyle.OutOfStockBackground;
            }
            if (product.Discount > 15)
            {
                return AppStyle.DiscountBackground;
            }
            return AppStyle.MainBackground;
        }
        private void ShowPrice()
        {
            pricePanel.BackColor = Color.White;
            foreach (Label label in new[] { priceCaptionLabel, oldPriceLabel, finalPriceLabel })
            {
                label.BackColor = Color.White;
                label.ForeColor = Color.Black;
                label.Font = AppStyle.MainFont;
            }
            priceCaptionLabel.Text = "Цена: ";
            if (Product.Discount > 0)
            {
                decimal finalPrice = Math.Round(Product.Price * (1 - Product.Discount / 100m), 2);
                oldPriceLabel.Visible = true;
                oldPriceLabel.Text = FormatPrice(Product.Price);
                oldPriceLabel.ForeColor = Color.Red;
                oldPriceLabel.Font = AppStyle.StrikeoutFont;
                finalPriceLabel.Text = FormatPrice(finalPrice);
                finalPriceLabel.Margin = new Padding(8, 0, 0, 0);
            }
            else
            {
                oldPriceLabel.Visible = false;
                finalPriceLabel.Text = FormatPrice(Product.Price);
                finalPriceLabel.Margin = new Padding(0);
            }
        }
        private void ShowDiscount()
        {
            discountPanel.BackColor = Color.White;
            captionLabel.BackColor = Color.White;
            captionLabel.ForeColor = Color.Black;
            captionLabel.Font = AppStyle.MainFont;
            percentLabel.BackColor = Color.White;
            percentLabel.ForeColor = AppStyle.Accent;
            percentLabel.Font = AppStyle.PercentFont;
            percentLabel.Text = Product.Discount.ToString("0.##") + "%";
        }
        private static string FormatPrice(decimal price)
        {
            return price.ToString("N2") + " руб.";
        }
        private static string ToOneLine(string text)
        {
            return (text ?? "").Replace("\r", " ").Replace("\n", " ");
        }
        private void ProductCardControl_Disposed(object sender, EventArgs e)
        {
            if (photoBox.Image != null)
            {
                photoBox.Image.Dispose();
            }
        }
    }
}
