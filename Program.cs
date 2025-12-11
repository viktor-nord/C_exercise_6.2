using Newtonsoft.Json;

namespace exercise6_2
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string url = "https://dummyjson.com/products";
            HttpClient client = new HttpClient();
            try
            {
                var responce = await client.GetAsync(url);
                string jsonResponce = await responce.Content.ReadAsStringAsync();
                Console.WriteLine(jsonResponce + "\n");
                var products = JsonConvert.DeserializeObject<Root>(jsonResponce);
                foreach (var item in products.products)
                {
                    Console.WriteLine($"\nID: {item.id} \nProduct: {item.title}");
                    for (int i = 0; i < item.images.Count; i++)
                    {
                        Console.WriteLine(string.Format("Picture: {0}", item.images[i].ToString()));
                    }
                }
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                client.Dispose();
            }
        }
    }
}

// Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
public class Dimensions
{
    public double width { get; set; }
    public double height { get; set; }
    public double depth { get; set; }
}

public class Meta
{
    public DateTime createdAt { get; set; }
    public DateTime updatedAt { get; set; }
    public string barcode { get; set; }
    public string qrCode { get; set; }
}

public class Product
{
    public int id { get; set; }
    public string title { get; set; }
    public string description { get; set; }
    public string category { get; set; }
    public double price { get; set; }
    public double discountPercentage { get; set; }
    public double rating { get; set; }
    public int stock { get; set; }
    public List<string> tags { get; set; }
    public string brand { get; set; }
    public string sku { get; set; }
    public int weight { get; set; }
    public Dimensions dimensions { get; set; }
    public string warrantyInformation { get; set; }
    public string shippingInformation { get; set; }
    public string availabilityStatus { get; set; }
    public List<Review> reviews { get; set; }
    public string returnPolicy { get; set; }
    public int minimumOrderQuantity { get; set; }
    public Meta meta { get; set; }
    public List<string> images { get; set; }
    public string thumbnail { get; set; }
}

public class Review
{
    public int rating { get; set; }
    public string comment { get; set; }
    public DateTime date { get; set; }
    public string reviewerName { get; set; }
    public string reviewerEmail { get; set; }
}

public class Root
{
    public List<Product> products { get; set; }
    public int total { get; set; }
    public int skip { get; set; }
    public int limit { get; set; }
}

