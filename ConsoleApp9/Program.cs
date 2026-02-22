using System;
using System.Collections.Generic;

namespace OnlineStore
{
    class Program
    {
        static void Main(string[] args)
        {
            var address = new Address("Караганда", "19 микрорайон", "55");
            var customer = new Customer("Виктория", "+7-701-670-19-57");

            var delivery = new HomeDelivery(address, "Курьер Лео");

            var order = new Order<HomeDelivery>(customer, delivery);

            order.AddProduct(new Product("Айфон", 90000m), 1);
            order.AddProduct(new Product("Стекло", 1000m), 2);

            order.PrintOrderInfo();

            Console.ReadLine();
        }
    }

    // ================== ДОСТАВКА ==================

    abstract class Delivery
    {
        protected Address Address { get; }

        protected Delivery(Address address)
        {
            Address = address;
        }

        public abstract string GetDeliveryInfo();
    }

    class HomeDelivery : Delivery
    {
        public string CourierName { get; }

        public HomeDelivery(Address address, string courierName)
            : base(address)
        {
            CourierName = courierName;
        }

        public override string GetDeliveryInfo()
        {
            return $"Доставка курьером {CourierName}, адрес: {Address}";
        }
    }

    class PickPointDelivery : Delivery
    {
        public string Company { get; }
        public string PointCode { get; }

        public PickPointDelivery(Address address, string company, string pointCode)
            : base(address)
        {
            Company = company;
            PointCode = pointCode;
        }

        public override string GetDeliveryInfo()
        {
            return $"Пункт выдачи {Company}, код {PointCode}, адрес: {Address}";
        }
    }

    class ShopDelivery : Delivery
    {
        public string ShopName { get; }

        public ShopDelivery(Address address, string shopName)
            : base(address)
        {
            ShopName = shopName;
        }

        public override string GetDeliveryInfo()
        {
            return $"Самовывоз из магазина {ShopName}, адрес: {Address}";
        }
    }

    // ================== ОСНОВНЫЕ СУЩНОСТИ ==================

    class Address
    {
        public string City { get; }
        public string Street { get; }
        public string House { get; }

        public Address(string city, string street, string house)
        {
            City = city;
            Street = street;
            House = house;
        }

        public override string ToString()
        {
            return $"{City}, {Street}, {House}";
        }
    }

    class Customer
    {
        public string Name { get; }
        public string Phone { get; }

        public Customer(string name, string phone)
        {
            Name = name;
            Phone = phone;
        }
    }

    class Product
    {
        public string Name { get; }
        public decimal Price { get; }

        public Product(string name, decimal price)
        {
            Name = name;
            Price = price >= 0 ? price : 0;
        }
    }

    class OrderItem
    {
        public Product Product { get; }
        public int Quantity { get; }

        public decimal TotalPrice => Product.Price * Quantity;

        public OrderItem(Product product, int quantity)
        {
            Product = product;
            Quantity = quantity > 0 ? quantity : 1;
        }
    }

    // ================== СИСТЕМА ЗАКАЗОВ ==================

    static class OrderNumberGenerator
    {
        private static int _lastNumber = 1000;

        public static int Generate()
        {
            return ++_lastNumber;
        }
    }

    class Order<TDelivery> where TDelivery : Delivery
    {
        private readonly List<OrderItem> _items = new();

        public int Number { get; }
        public Customer Customer { get; }
        public TDelivery Delivery { get; }

        public decimal TotalPrice
        {
            get
            {
                decimal sum = 0;
                foreach (var item in _items)
                {
                    sum += item.TotalPrice;
                }
                return sum;
            }
        }

        public Order(Customer customer, TDelivery delivery)
        {
            Number = OrderNumberGenerator.Generate();
            Customer = customer;
            Delivery = delivery;
        }

        public void AddProduct(Product product, int quantity)
        {
            _items.Add(new OrderItem(product, quantity));
        }

        public void PrintOrderInfo()
        {
            Console.WriteLine($"Заказ №{Number}");
            Console.WriteLine($"Покупатель: {Customer.Name}");
            Console.WriteLine(Delivery.GetDeliveryInfo());
            Console.WriteLine("Товары:");

            foreach (var item in _items)
            {
                Console.WriteLine($"{item.Product.Name} x{item.Quantity} = {item.TotalPrice} ₽");
            }

            Console.WriteLine($"Итого: {TotalPrice} ₽");
        }
    }
}

