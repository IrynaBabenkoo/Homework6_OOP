using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.IO;
using System.Linq;

public class PublishingHouse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Adress { get; set; }
}

public class Book
{
    [JsonIgnore]
    public int PublishingHouseId { get; set; }

    [JsonProperty("Title")]
    public string Name { get; set; }

    public PublishingHouse PublishingHouse { get; set; }
}

public class BookOutput
{
    [JsonIgnore]
    public int PublishingHouseId { get; set; }

    [JsonProperty("Name")]
    public string Name { get; set; }

    public PublishingHouse PublishingHouse { get; set; }
}


public class Program
{
    public static void Main()
    {
        var jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "book.json");

        var json = File.ReadAllText(jsonPath);

        var books = JsonConvert.DeserializeObject<List<Book>>(json);

        Console.WriteLine("--- Результат десеріалізації  ---");
        foreach (var book in books)
        {
            Console.WriteLine($"Title: {book.Name}");
            Console.WriteLine($"Publishing House: {book.PublishingHouse.Name}");
        }
        Console.WriteLine("----------------------------------------------------------");

        if (books.Any())
        {
            var originalBook = books.First();

            var outputBook = new BookOutput
            {
                Name = originalBook.Name,
                PublishingHouse = originalBook.PublishingHouse,
                PublishingHouseId = originalBook.PublishingHouseId
            };

            var jsonOutput = JsonConvert.SerializeObject(outputBook, Formatting.Indented);

            Console.WriteLine("\n--- Результат Серіалізації  ---");
            Console.WriteLine(jsonOutput);
        }
    }
}