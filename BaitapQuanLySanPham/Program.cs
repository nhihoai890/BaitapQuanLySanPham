using BaitapQuanLySanPham;

class Program
{
    static void Main(string[] args)
    {
        List<Product> products = new List<Product>() {
            new Product(1, "Laptop", 1500.0, "Dien Tu"),
            new Product(2, "DienThoai", 800.0, "Dien Tu"),
            new Product(3, "Ban", 200.0, "Noi That"),
            new Product(4, "Ghe", 100.0, "Noi That"),
            new Product(5, "Headphones", 150.0, "Dien Tu")

        };

        //Lay san pham > 500
        var expensive = products.Where(p => p.Price > 500);
        Console.WriteLine("San pham co gia > 500:");
        foreach (var product in expensive)
        {
            Console.WriteLine($"{product.Name} - {product.Price}");
        }

        //Sap xep theo price tang dan
        var sortedPrice = products.OrderBy(p => p.Price).ToList();
        Console.WriteLine("\nSan pham sap xep theo gia tang dan:");
        foreach (var product in sortedPrice)
        {
            Console.WriteLine($"{product.Name} - {product.Price}");
        }

        //Lay 3 san pham re nhat
        var cheapest = products.OrderBy(p => p.Price).Take(3);
        Console.WriteLine("\n3 san pham re nhat:");
        foreach (var product in cheapest)
        {
            Console.WriteLine($"{product.Name} - {product.Price}");
        }

        //Tìm kiếm và hiển thị các mặt hàng theo tên nhập vào từ bàn phím
        Console.WriteLine("\nNhap ten san pham can tim:");
        string searchName = Console.ReadLine();
        var search = products.Where(p => p.Name.ToLower().Contains(searchName.ToLower()));
        Console.WriteLine("Ket qua tim kiem:");
        foreach (var p in search)
        {
            Console.WriteLine(p.Name + " - " + p.Price);
        }

        //Thong Ke
        //Tong gia tri san pham
        double total = products.Sum(p => p.Price);
        Console.WriteLine($"\nTong gia tri san pham: {total}");

        //gia tri trung binh
        double average = products.Average(p => p.Price);
        Console.WriteLine($"Gia tri trung binh: {average}");

        Console.ReadKey();

    }
}