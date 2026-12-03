using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Windows.Forms;

namespace BikeDrive
{
    public partial class ProductEditForm : Form
    {
        private static readonly CultureInfo RussianCulture = new CultureInfo("ru-RU");

        private int productId;
        private string currentPhoto;
        private string selectedPhotoPath;
        public ProductEditForm()
        {
            InitializeComponent();
            AppStyle.ApplyToForm(this);
            AppStyle.StyleAccentButton(saveButton);
            AppStyle.StyleSecondaryButton(choosePhotoButton);
            AppStyle.StyleSecondaryButton(deleteButton);
            AppStyle.StyleSecondaryButton(backButton);
            articleTextBox.MaxLength = 20;
            titleTextBox.MaxLength = 250;
            manufacturerComboBox.MaxLength = 100;
            unitComboBox.MaxLength = 20;
            var toolTip = new ToolTip();
            toolTip.SetToolTip(priceTextBox, "Не меньше 0, не более двух знаков после запятой");
            toolTip.SetToolTip(stockTextBox, "Целое число не меньше 0");
            toolTip.SetToolTip(discountTextBox, "Число от 0 до 100");
            Load += ProductEditForm_Load;
            choosePhotoButton.Click += ChoosePhotoButton_Click;
            saveButton.Click += SaveButton_Click;
            deleteButton.Click += DeleteButton_Click;
            backButton.Click += BackButton_Click;
        }
        public ProductEditForm(int productId) : this()
        {
            this.productId = productId;
        }
        private void ProductEditForm_Load(object sender, EventArgs e)
        {
            bool isEditing = productId != 0;
            Text = isEditing ? "ВелосипедДрайв — Редактирование товара" : "ВелосипедДрайв — Добавление товара";
            idLabel.Visible = isEditing;
            idTextBox.Visible = isEditing;
            deleteButton.Visible = isEditing;
            idTextBox.Text = isEditing ? productId.ToString() : "";
            LoadLookups();
            if (isEditing)
            {
                LoadProduct();
            }
            else
            {
                photoBox.Image = ImageHelper.LoadProductImage(null);
            }
        }
        private void LoadLookups()
        {
            try
            {
                categoryComboBox.DisplayMember = "Title";
                categoryComboBox.ValueMember = "Id";
                categoryComboBox.DataSource = ProductRepository.GetCategories();
                categoryComboBox.SelectedIndex = -1;
                supplierComboBox.DisplayMember = "Title";
                supplierComboBox.ValueMember = "Id";
                supplierComboBox.DataSource = ProductRepository.GetSuppliers();
                supplierComboBox.SelectedIndex = -1;
                manufacturerComboBox.Items.AddRange(ProductRepository.GetManufacturerTitles().ToArray());
                unitComboBox.Items.AddRange(ProductRepository.GetUnitTitles().ToArray());
            }
            catch (Exception ex)
            {
                ShowError("Не удалось загрузить справочники из базы данных.\n\n" + ex.Message);
            }
        }
        private void LoadProduct()
        {
            try
            {
                ProductEditData data = ProductRepository.GetProductForEdit(productId);
                if (data == null)
                {
                    ShowError("Товар не найден в базе данных. Закройте форму и обновите список.");
                    Close();
                    return;
                }
                articleTextBox.Text = data.Article;
                titleTextBox.Text = data.Title;
                descriptionTextBox.Text = data.Description;
                manufacturerComboBox.Text = data.Manufacturer;
                unitComboBox.Text = data.Unit;
                priceTextBox.Text = data.Price.ToString("0.00", RussianCulture);
                stockTextBox.Text = data.StockQuantity.ToString();
                discountTextBox.Text = data.Discount.ToString("0.##", RussianCulture);
                categoryComboBox.SelectedValue = data.CategoryId;
                supplierComboBox.SelectedValue = data.SupplierId;
                currentPhoto = data.Photo;
                photoBox.Image = ImageHelper.LoadProductImage(currentPhoto);
            }
            catch (Exception ex)
            {
                ShowError("Не удалось загрузить данные товара.\n\n" + ex.Message);
            }
        }
        private void ChoosePhotoButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Выберите фото товара";
                dialog.Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                try
                {
                    Image preview = ImageHelper.LoadImageCopy(dialog.FileName);
                    Image oldImage = photoBox.Image;
                    photoBox.Image = preview;
                    selectedPhotoPath = dialog.FileName;
                    if (oldImage != null)
                    {
                        oldImage.Dispose();
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show(
                        "Не удалось открыть выбранный файл. Выберите изображение в формате JPG или PNG.", "Ошибка файла", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        private void SaveButton_Click(object sender, EventArgs e)
        {
            ProductEditData data;
            if (!TryReadForm(out data))
            {
                return;
            }
            string newPhotoFile = null;
            try
            {
                if (ProductRepository.ArticleExists(data.Article, productId))
                {
                    ShowValidationError(
                        "Товар с артикулом «" + data.Article + "» уже есть в базе. Введите другой артикул.",
                        articleTextBox);
                    return;
                }
                string oldPhoto = currentPhoto;
                data.Id = productId;
                data.Photo = currentPhoto;
                if (selectedPhotoPath != null)
                {
                    newPhotoFile = ImageHelper.SaveResizedProductImage(selectedPhotoPath);
                    data.Photo = newPhotoFile;
                }
                int savedId = ProductRepository.SaveProduct(data);
                if (newPhotoFile != null&& !string.IsNullOrWhiteSpace(oldPhoto) && ProductRepository.CountProductsWithPhoto(oldPhoto, savedId) == 0)
                {
                    ImageHelper.DeleteProductImage(oldPhoto);
                }
                MessageBox.Show("Данные товара сохранены.", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                ImageHelper.DeleteProductImage(newPhotoFile);
                ShowError("Не удалось сохранить товар. Проверьте введённые данные и подключение к базе.\n\n" + ex.Message);
            }
        }
        private void DeleteButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (ProductRepository.IsProductInOrders(productId))
                {
                    MessageBox.Show(
                        "Этот товар нельзя удалить, потому что он есть в заказах.\n" +
                        "Сначала удалите заказы с этим товаром или уберите его из заказов.",
                        "Удаление невозможно", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult answer = MessageBox.Show(
                    "Удалить товар «" + titleTextBox.Text + "»?\nЭто действие нельзя отменить.",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (answer != DialogResult.Yes)
                {
                    return;
                }
                ProductRepository.DeleteProduct(productId);
                if (!string.IsNullOrWhiteSpace(currentPhoto) && ProductRepository.CountProductsWithPhoto(currentPhoto, productId) == 0)
                {
                    ImageHelper.DeleteProductImage(currentPhoto);
                }
                MessageBox.Show("Товар удалён.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                ShowError("Не удалось удалить товар.\n\n" + ex.Message);
            }
        }
        private void BackButton_Click(object sender, EventArgs e)
        {
            Close();
        }
        private bool TryReadForm(out ProductEditData data)
        {
            data = null;
            string article = articleTextBox.Text.Trim();
            string title = titleTextBox.Text.Trim();
            string manufacturer = manufacturerComboBox.Text.Trim();
            string unit = unitComboBox.Text.Trim();
            if (article.Length == 0)
            {
                return ShowValidationError("Введите артикул товара.", articleTextBox);
            }
            if (title.Length == 0)
            {
                return ShowValidationError("Введите наименование товара.", titleTextBox);
            }
            if (categoryComboBox.SelectedValue == null)
            {
                return ShowValidationError("Выберите категорию товара из списка.", categoryComboBox);
            }
            if (manufacturer.Length == 0)
            {
                return ShowValidationError("Укажите производителя товара.", manufacturerComboBox);
            }
            if (supplierComboBox.SelectedValue == null)
            {
                return ShowValidationError("Выберите поставщика из списка.", supplierComboBox);
            }
            decimal price;
            if (!TryParseDecimal(priceTextBox.Text, out price))
            {
                return ShowValidationError("Цена должна быть числом, например 15990,50.", priceTextBox);
            }
            if (price < 0)
            {
                return ShowValidationError("Цена не может быть отрицательной. Введите число 0 или больше.", priceTextBox);
            }
            if (Math.Round(price, 2) != price)
            {
                return ShowValidationError("Укажите цену не более чем с двумя знаками после запятой.", priceTextBox);
            }
            if (price > 99999999.99m)
            {
                return ShowValidationError("Слишком большая цена. Максимум 99 999 999,99.", priceTextBox);
            }
            if (unit.Length == 0)
            {
                return ShowValidationError("Укажите единицу измерения, например «шт.».", unitComboBox);
            }
            int stock;
            if (!int.TryParse(stockTextBox.Text.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out stock))
            {
                return ShowValidationError("Количество на складе должно быть целым числом, например 12.", stockTextBox);
            }
            if (stock < 0)
            {
                return ShowValidationError(
                    "Количество на складе не может быть отрицательным. Введите число 0 или больше.", stockTextBox);
            }
            decimal discount;
            if (!TryParseDecimal(discountTextBox.Text, out discount))
            {
                return ShowValidationError("Скидка должна быть числом от 0 до 100, например 15.", discountTextBox);
            }
            if (discount < 0 || discount > 100)
            {
                return ShowValidationError("Скидка должна быть в пределах от 0 до 100 процентов.", discountTextBox);
            }
            if (Math.Round(discount, 2) != discount)
            {
                return ShowValidationError("Укажите скидку не более чем с двумя знаками после запятой.", discountTextBox);
            }
            data = new ProductEditData();
            data.Article = article;
            data.Title = title;
            data.CategoryId = (int)categoryComboBox.SelectedValue;
            data.Description = descriptionTextBox.Text.Trim();
            data.Manufacturer = manufacturer;
            data.SupplierId = (int)supplierComboBox.SelectedValue;
            data.Price = price;
            data.Unit = unit;
            data.StockQuantity = stock;
            data.Discount = discount;
            return true;
        }
        private static bool TryParseDecimal(string text, out decimal value)
        {
            string normalized = text.Trim().Replace('.', ',');
            NumberStyles styles = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
            return decimal.TryParse(normalized, styles, RussianCulture, out value);
        }
        private static bool ShowValidationError(string message, Control field)
        {
            MessageBox.Show(message, "Проверьте данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            field.Focus();
            return false;
        }
        private static void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (photoBox.Image != null)
            {
                photoBox.Image.Dispose();
                photoBox.Image = null;
            }
            base.OnFormClosed(e);
        }
    }
}
