using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BikeDrive
{
    public enum UserRole
    {
        Guest,
        Client,
        Manager,
        Admin
    }
    public class CurrentUser
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public UserRole Role { get; set; }

        public static CurrentUser CreateGuest()
        {
            var guest = new CurrentUser();
            guest.Id = 0;
            guest.FullName = "Гость";
            guest.Role = UserRole.Guest;
            return guest;
        }
        public string RoleTitle
        {
            get
            {
                switch (Role)
                {
                    case UserRole.Admin:
                        return "Администратор";
                    case UserRole.Manager:
                        return "Менеджер";
                    case UserRole.Client:
                        return "Авторизированный клиент";
                    default:
                        return "Гость";
                }
            }
        }
    }
    public class ProductItem
    {
        public int Id { get; set; }
        public string Article { get; set; }
        public string Title { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string Manufacturer { get; set; }
        public string Supplier { get; set; }
        public decimal Price { get; set; }
        public string Unit { get; set; }
        public int StockQuantity { get; set; }
        public decimal Discount { get; set; }
        public string Photo { get; set; }
    }
    public class LookupItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public override string ToString()
        {
            return Title;
        }
    }
    public class ProductEditData
    {
        public int Id { get; set; }
        public string Article { get; set; }
        public string Title { get; set; }
        public int CategoryId { get; set; }
        public string Description { get; set; }
        public string Manufacturer { get; set; }
        public int SupplierId { get; set; }
        public decimal Price { get; set; }
        public string Unit { get; set; }
        public int StockQuantity { get; set; }
        public decimal Discount { get; set; }
        public string Photo { get; set; }
    }
    public class OrderListItem
    {
        public int Id { get; set; }
        public string ItemsText { get; set; }
        public string StatusTitle { get; set; }
        public string PickupAddress { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }
    }
    public class OrderEditData
    {
        public int Id { get; set; }
        public string ItemsText { get; set; }
        public int OrderStatusId { get; set; }
        public int PickupPointId { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int ReceiveCode { get; set; }
    }
    public class OrderLine
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
    internal class Models
    {
    }
}
