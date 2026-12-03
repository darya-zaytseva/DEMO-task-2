using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BikeDrive
{
    public partial class OrderEditForm : Form
    {
        private int orderId;
        private Dictionary<string, int> productIds = new Dictionary<string, int>();
        public OrderEditForm()
        {
            InitializeComponent();
            AppStyle.ApplyToForm(this);
            AppStyle.StyleAccentButton(saveButton);
            AppStyle.StyleSecondaryButton(deleteButton);
            AppStyle.StyleSecondaryButton(backButton);
            Load += OrderEditForm_Load;
            saveButton.Click += SaveButton_Click;
            deleteButton.Click += DeleteButton_Click;
            backButton.Click += BackButton_Click;
        }
        public OrderEditForm(int orderId) : this()
        {
            this.orderId = orderId;
        }
        private void OrderEditForm_Load(object sender, EventArgs e)
        {
            bool isEditing = orderId != 0;
            Text = isEditing
                ? "ВелосипедДрайв — Редактирование заказа №" + orderId
                : "ВелосипедДрайв — Добавление заказа";
            deleteButton.Visible = isEditing;
            LoadLookups();
            if (isEditing)
            {
                LoadOrder();
            }
            else
            {
                orderDatePicker.Value = DateTime.Today;
                deliveryDatePicker.Value = DateTime.Today.AddDays(7);
                codeTextBox.Text = OrderRepository.GetNextReceiveCode().ToString();
            }
        }
        private void LoadLookups()
        {
            try
            {
                BindComboBox(statusComboBox, OrderRepository.GetOrderStatuses());
                BindComboBox(pickupComboBox, OrderRepository.GetPickupPoints());
                BindComboBox(clientComboBox, OrderRepository.GetUsers());
                productIds = OrderRepository.GetProductIdsByArticle();
            }
            catch (Exception ex)
            {
                ShowError("Не удалось загрузить справочники из базы данных.\n\n" + ex.Message);
            }
        }
        private static void BindComboBox(ComboBox comboBox, List<LookupItem> items)
        {
            comboBox.DisplayMember = "Title";
            comboBox.ValueMember = "Id";
            comboBox.DataSource = items;
            comboBox.SelectedIndex = -1;
        }
        private void LoadOrder()
        {
            try
            {
                OrderEditData data = OrderRepository.GetOrderForEdit(orderId);
                if (data == null)
                {
                    ShowError("Заказ не найден в базе данных. Закройте форму и обновите список.");
                    Close();
                    return;
                }
                itemsTextBox.Text = data.ItemsText;
                statusComboBox.SelectedValue = data.OrderStatusId;
                clientComboBox.SelectedValue = data.UserId;
                pickupComboBox.SelectedValue = data.PickupPointId;
                orderDatePicker.Value = data.OrderDate;
                deliveryDatePicker.Value = data.DeliveryDate;
                codeTextBox.Text = data.ReceiveCode.ToString();
            }
            catch (Exception ex)
            {
                ShowError("Не удалось загрузить данные заказа.\n\n" + ex.Message);
            }
        }
        private void SaveButton_Click(object sender, EventArgs e)
        {
            OrderEditData data;
            List<OrderLine> lines;
            if (!TryReadForm(out data, out lines))
            {
                return;
            }
            try
            {
                data.Id = orderId;
                OrderRepository.SaveOrder(data, lines);
                MessageBox.Show("Данные заказа сохранены.", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                ShowError("Не удалось сохранить заказ. Проверьте введённые данные и подключение к базе.\n\n" + ex.Message);
            }
        }
        private void DeleteButton_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                "Удалить заказ №" + orderId + "?\nЭто действие нельзя отменить.",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes)
            {
                return;
            }
            try
            {
                OrderRepository.DeleteOrder(orderId);
                MessageBox.Show("Заказ удалён.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                ShowError("Не удалось удалить заказ.\n\n" + ex.Message);
            }
        }
        private void BackButton_Click(object sender, EventArgs e)
        {
            Close();
        }
        private bool TryReadForm(out OrderEditData data, out List<OrderLine> lines)
        {
            data = null;
            if (!TryParseItems(itemsTextBox.Text, out lines))
            {
                return false;
            }
            if (statusComboBox.SelectedValue == null)
            {
                return ShowValidationError("Выберите статус заказа из списка.", statusComboBox);
            }
            if (clientComboBox.SelectedValue == null)
            {
                return ShowValidationError("Выберите клиента из списка.", clientComboBox);
            }
            if (pickupComboBox.SelectedValue == null)
            {
                return ShowValidationError("Выберите адрес пункта выдачи из списка.", pickupComboBox);
            }
            if (deliveryDatePicker.Value.Date < orderDatePicker.Value.Date)
            {
                return ShowValidationError(
                    "Дата выдачи не может быть раньше даты заказа. Измените одну из дат.", deliveryDatePicker);
            }
            data = new OrderEditData();
            data.OrderStatusId = (int)statusComboBox.SelectedValue;
            data.UserId = (int)clientComboBox.SelectedValue;
            data.PickupPointId = (int)pickupComboBox.SelectedValue;
            data.OrderDate = orderDatePicker.Value.Date;
            data.DeliveryDate = deliveryDatePicker.Value.Date;
            data.ReceiveCode = int.Parse(codeTextBox.Text, CultureInfo.InvariantCulture);
            return true;
        }
        private bool TryParseItems(string text, out List<OrderLine> lines)
        {
            lines = new List<OrderLine>();
            List<string> parts = text.Split(',').Select(part => part.Trim()).ToList();
            if (text.Trim().Length == 0 || parts.Count % 2 != 0 || parts.Any(part => part.Length == 0))
            {
                return ShowValidationError(
                    "Укажите артикулы и количество парами через запятую, например: G843H5, 2, F325D4, 1.",
                    itemsTextBox);
            }
            for (int index = 0; index < parts.Count; index += 2)
            {
                string article = parts[index];
                int productId;
                int quantity;
                if (!productIds.TryGetValue(OrderRepository.NormalizeArticle(article), out productId))
                {
                    return ShowValidationError(
                        "Товар с артикулом «" + article + "» не найден. Проверьте артикул.", itemsTextBox);
                }
                if (!int.TryParse(parts[index + 1], NumberStyles.None, CultureInfo.InvariantCulture, out quantity)
                    || quantity <= 0)
                {
                    return ShowValidationError(
                        "Количество для артикула «" + article + "» должно быть целым числом больше 0.", itemsTextBox);
                }
                if (lines.Any(line => line.ProductId == productId))
                {
                    return ShowValidationError(
                        "Артикул «" + article + "» указан дважды. Объедините позиции, сложив количество.", itemsTextBox);
                }
                var item = new OrderLine();
                item.ProductId = productId;
                item.Quantity = quantity;
                lines.Add(item);
            }
            return true;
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
    }
}
