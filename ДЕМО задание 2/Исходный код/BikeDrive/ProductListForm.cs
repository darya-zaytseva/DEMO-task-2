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
    public partial class ProductListForm : Form
    {
        private CurrentUser currentUser;
        private List<ProductItem> allProducts = new List<ProductItem>();
        public ProductListForm()
        {
            InitializeComponent();
            AppStyle.ApplyToForm(this);
            headerPanel.BackColor = AppStyle.SecondaryBackground;
            logoPictureBox.Image = Properties.Resources.Logo;
            logoPictureBox.BackColor = Color.White;
            titleLabel.ForeColor = Color.White;
            userLabel.ForeColor = Color.White;
            userLabel.Font = AppStyle.BoldFont;
            roleLabel.ForeColor = Color.White;
            AppStyle.StyleAccentButton(logoutButton);
            AppStyle.StyleAccentButton(addProductButton);
            addProductButton.Click += AddProductButton_Click;
            AppStyle.StyleAccentButton(ordersButton);
            ordersButton.Click += OrdersButton_Click;
            Load += ProductListForm_Load;
            logoutButton.Click += LogoutButton_Click;
            productsFlowPanel.SizeChanged += ProductsFlowPanel_SizeChanged;
        }
        public ProductListForm(CurrentUser user) : this()
        {
            currentUser = user;
        }
        private void ProductListForm_Load(object sender, EventArgs e)
        {
            if (currentUser == null)
            {
                return;
            }
            Text = "ВелосипедДрайв — Список товаров";
            userLabel.Text = currentUser.FullName;
            roleLabel.Text = currentUser.RoleTitle;
            logoutButton.Text = currentUser.Role == UserRole.Guest ? "Ко входу" : "Выйти";
            toolsPanel.Visible = currentUser.Role == UserRole.Manager || currentUser.Role == UserRole.Admin;
            addProductButton.Visible = currentUser.Role == UserRole.Admin;
            ordersButton.Visible = currentUser.Role == UserRole.Manager || currentUser.Role == UserRole.Admin;
            FillToolsPanel();
            LoadProducts();
            searchTextBox.TextChanged += Filters_Changed;
            sortComboBox.SelectedIndexChanged += Filters_Changed;
            filterComboBox.SelectedIndexChanged += Filters_Changed;
        }
        private void OrdersButton_Click(object sender, EventArgs e)
        {
            using (var ordersForm = new OrdersForm(currentUser))
            {
                ordersForm.ShowDialog(this);
            }
        }
        private void FillToolsPanel()
        {
            sortComboBox.Items.Clear();
            sortComboBox.Items.Add("Без сортировки");
            sortComboBox.Items.Add("Остаток: по возрастанию");
            sortComboBox.Items.Add("Остаток: по убыванию");
            sortComboBox.Items.Add("Цена: по возрастанию");
            sortComboBox.Items.Add("Цена: по убыванию");
            sortComboBox.Items.Add("Скидка: по возрастанию");
            sortComboBox.Items.Add("Скидка: по убыванию");
            sortComboBox.SelectedIndex = 0;
            filterComboBox.Items.Clear();
            filterComboBox.Items.Add("Все диапазоны");
            filterComboBox.Items.Add("0–11,99%");
            filterComboBox.Items.Add("12–18,99%");
            filterComboBox.Items.Add("19% и более");
            filterComboBox.SelectedIndex = 0;
        }
        private void LoadProducts()
        {
            try
            {
                allProducts = ProductRepository.GetProducts();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить список товаров из базы данных.\n" +
                    "Проверьте, что SQL Server запущен и база BikeDriveDB существует.\n\n" + ex.Message,
                    "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Filters_Changed(object sender, EventArgs e)
        {
            ApplyFilters();
        }
        private void ApplyFilters()
        {
            IEnumerable<ProductItem> products = allProducts;
            products = FilterByDiscount(products);
            products = FilterBySearch(products);
            products = SortProducts(products);
            List<ProductItem> visibleProducts = products.ToList();
            ShowCards(visibleProducts);
            countLabel.Text = "Найдено: " + visibleProducts.Count + " из " + allProducts.Count;
        }
        private IEnumerable<ProductItem> FilterByDiscount(IEnumerable<ProductItem> products)
        {
            switch (filterComboBox.SelectedIndex)
            {
                case 1:
                    return products.Where(product => product.Discount < 12);
                case 2:
                    return products.Where(product => product.Discount >= 12 && product.Discount < 19);
                case 3:
                    return products.Where(product => product.Discount >= 19);
                default:
                    return products;
            }
        }
        private IEnumerable<ProductItem> FilterBySearch(IEnumerable<ProductItem> products)
        {
            string[] words = searchTextBox.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
            {
                return products;
            }
            return products.Where(product => ContainsAllWords(product, words));
        }
        private static bool ContainsAllWords(ProductItem product, string[] words)
        {
            string searchText = string.Join(" ", new[]
            {
                product.Article,
                product.Title,
                product.Category,
                product.Description,
                product.Manufacturer,
                product.Supplier,
                product.Unit
            });
            foreach (string word in words)
            {
                if (searchText.IndexOf(word, StringComparison.CurrentCultureIgnoreCase) < 0)
                {
                    return false;
                }
            }
            return true;
        }
        private IEnumerable<ProductItem> SortProducts(IEnumerable<ProductItem> products)
        {
            switch (sortComboBox.SelectedIndex)
            {
                case 1:
                    return products.OrderBy(product => product.StockQuantity);
                case 2:
                    return products.OrderByDescending(product => product.StockQuantity);
                case 3:
                    return products.OrderBy(product => product.Price);
                case 4:
                    return products.OrderByDescending(product => product.Price);
                case 5:
                    return products.OrderBy(product => product.Discount);
                case 6:
                    return products.OrderByDescending(product => product.Discount);
                default:
                    return products;
            }
        }
        private void ShowCards(List<ProductItem> products)
        {
            productsFlowPanel.SuspendLayout();
            ClearCards();
            foreach (ProductItem product in products)
            {
                var card = new ProductCardControl(product);
                if (currentUser.Role == UserRole.Admin)
                {
                    card.EnableClick(OpenEditForm);
                }
                productsFlowPanel.Controls.Add(card);
            }
            if (products.Count == 0 && allProducts.Count > 0)
            {
                var emptyLabel = new Label();
                emptyLabel.Text = "По вашему запросу товары не найдены. Измените условия поиска или фильтра.";
                emptyLabel.Font = AppStyle.BoldFont;
                emptyLabel.ForeColor = AppStyle.Accent;
                emptyLabel.AutoSize = true;
                productsFlowPanel.Controls.Add(emptyLabel);
            }
            ResizeCards();
            productsFlowPanel.ResumeLayout();
        }
        private void ClearCards()
        {
            List<Control> oldCards = productsFlowPanel.Controls.Cast<Control>().ToList();
            productsFlowPanel.Controls.Clear();
            foreach (Control card in oldCards)
            {
                card.Dispose();
            }
        }
        private void ResizeCards()
        {
            int cardWidth = productsFlowPanel.ClientSize.Width
                - productsFlowPanel.Padding.Horizontal
                - SystemInformation.VerticalScrollBarWidth;
            foreach (ProductCardControl card in productsFlowPanel.Controls.OfType<ProductCardControl>())
            {
                card.Width = Math.Max(600, cardWidth);
            }
        }
        private void ProductsFlowPanel_SizeChanged(object sender, EventArgs e)
        {
            ResizeCards();
        }
        private bool isProductFormOpen;
        private void AddProductButton_Click(object sender, EventArgs e)
        {
            OpenProductForm(0);
        }
        private void OpenEditForm(ProductItem product)
        {
            OpenProductForm(product.Id);
        }
        private void OpenProductForm(int productId)
        {
            if (isProductFormOpen)
            {
                return;
            }
            isProductFormOpen = true;
            try
            {
                using (var editForm = productId == 0 ? new ProductEditForm() : new ProductEditForm(productId))
                {
                    editForm.ShowDialog(this);
                }
            }
            finally
            {
                isProductFormOpen = false;
            }
            LoadProducts();
        }
        private void LogoutButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}