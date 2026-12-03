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
    public partial class OrderCardControl : UserControl
    {
        public OrderListItem Order { get; private set; }
        public OrderCardControl()
        {
            InitializeComponent();
        }
        public OrderCardControl(OrderListItem order) : this()
        {
            Order = order;
            BackColor = AppStyle.MainBackground;
            Font = AppStyle.MainFont;
            articleLabel.Font = AppStyle.CardTitleFont;
            articleLabel.Text = order.ItemsText;
            statusLabel.Text = "Статус заказа: " + order.StatusTitle;
            addressLabel.Text = "Адрес пункта выдачи: " + order.PickupAddress;
            dateLabel.Text = "Дата заказа: " + order.OrderDate.ToString("dd.MM.yyyy");
            deliveryPanel.BackColor = AppStyle.SecondaryBackground;
            deliveryLabel.ForeColor = System.Drawing.Color.White;
            deliveryLabel.Font = AppStyle.BoldFont;
            deliveryLabel.Text = "Дата доставки\n" + order.DeliveryDate.ToString("dd.MM.yyyy");
        }
        public void EnableClick(Action<OrderListItem> clickHandler)
        {
            HookClick(this, clickHandler);
        }
        private void HookClick(Control control, Action<OrderListItem> clickHandler)
        {
            control.Cursor = Cursors.Hand;
            control.Click += (sender, e) => clickHandler(Order);
            foreach (Control child in control.Controls)
            {
                HookClick(child, clickHandler);
            }
        }
    }
}
