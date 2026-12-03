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
    public partial class OrdersForm : Form
    {
        private CurrentUser currentUser;
        private bool isOrderFormOpen;
        public OrdersForm()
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
            AppStyle.StyleAccentButton(addOrderButton);
            AppStyle.StyleAccentButton(backButton);
            Load += OrdersForm_Load;
            addOrderButton.Click += AddOrderButton_Click;
            backButton.Click += BackButton_Click;
            ordersFlowPanel.SizeChanged += OrdersFlowPanel_SizeChanged;
        }
        public OrdersForm(CurrentUser user) : this()
        {
            currentUser = user;
        }
        private void OrdersForm_Load(object sender, EventArgs e)
        {
            if (currentUser == null)
            {
                return;
            }
            Text = "ВелосипедДрайв — Заказы";
            userLabel.Text = currentUser.FullName;
            roleLabel.Text = currentUser.RoleTitle;
            addOrderButton.Visible = currentUser.Role == UserRole.Admin;
            LoadOrders();
        }
        private void LoadOrders()
        {
            try
            {
                List<OrderListItem> orders = OrderRepository.GetOrders();
                ordersFlowPanel.SuspendLayout();
                ClearCards();
                foreach (OrderListItem order in orders)
                {
                    var card = new OrderCardControl(order);
                    if (currentUser.Role == UserRole.Admin)
                    {
                        card.EnableClick(OpenEditForm);
                    }
                    ordersFlowPanel.Controls.Add(card);
                }
                if (orders.Count == 0)
                {
                    var emptyLabel = new Label();
                    emptyLabel.Text = "Заказов пока нет.";
                    emptyLabel.Font = AppStyle.BoldFont;
                    emptyLabel.ForeColor = AppStyle.Accent;
                    emptyLabel.AutoSize = true;
                    ordersFlowPanel.Controls.Add(emptyLabel);
                }
                ResizeCards();
                ordersFlowPanel.ResumeLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить список заказов из базы данных.\n" +
                    "Проверьте, что SQL Server запущен и база BikeDriveDB существует.\n\n" + ex.Message,
                    "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ClearCards()
        {
            List<Control> oldCards = ordersFlowPanel.Controls.Cast<Control>().ToList();
            ordersFlowPanel.Controls.Clear();
            foreach (Control card in oldCards)
            {
                card.Dispose();
            }
        }
        private void ResizeCards()
        {
            int cardWidth = ordersFlowPanel.ClientSize.Width
                - ordersFlowPanel.Padding.Horizontal
                - SystemInformation.VerticalScrollBarWidth;
            foreach (OrderCardControl card in ordersFlowPanel.Controls.OfType<OrderCardControl>())
            {
                card.Width = Math.Max(600, cardWidth);
            }
        }
        private void OrdersFlowPanel_SizeChanged(object sender, EventArgs e)
        {
            ResizeCards();
        }
        private void AddOrderButton_Click(object sender, EventArgs e)
        {
            OpenOrderForm(0);
        }
        private void OpenEditForm(OrderListItem order)
        {
            OpenOrderForm(order.Id);
        }
        private void OpenOrderForm(int orderId)
        {
            if (isOrderFormOpen)
            {
                return;
            }
            isOrderFormOpen = true;
            try
            {
                using (var editForm = orderId == 0 ? new OrderEditForm() : new OrderEditForm(orderId))
                {
                    editForm.ShowDialog(this);
                }
            }
            finally
            {
                isOrderFormOpen = false;
            }
            LoadOrders();
        }
        private void BackButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
