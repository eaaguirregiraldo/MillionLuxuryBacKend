using System;
using System.Net.Http;
using System.Threading.Tasks;
using Bogus;
using MongoDB.Bson;
using MongoDB.Driver;
using MillionLuxury.Domain.Entities;

var connectionString = "mongodb://localhost:27017";
var databaseName = "MillionLuxury";

try
{
    var client = new MongoClient(connectionString);
    var database = client.GetDatabase(databaseName);

    // Drop existing collections
    try
    {
        await database.DropCollectionAsync("Owners");
        await database.DropCollectionAsync("Properties");
    }
    catch
    {
        // Collections may not exist yet
    }

    var ownersCollection = database.GetCollection<Owner>("Owners");
    var propertiesCollection = database.GetCollection<Property>("Properties");

    // Validate curated Unsplash pools before generating owners & properties (so we don't insert invalid URLs)
    var validPropertyImagePool = await ValidateImagePoolAsync("property");
    var validOwnerPhotoPool = await ValidateImagePoolAsync("owner");

    // Generate fake owners
    var fakerForOwners = new Faker();
    var ownerFaker = new Faker<Owner>()
        .RuleFor(o => o.Name, f => f.Person.FullName)
        .RuleFor(o => o.Address, f => f.Address.FullAddress())
        .RuleFor(o => o.Photo, f => GenerateOwnerPhoto(fakerForOwners, validOwnerPhotoPool))
        .RuleFor(o => o.Birthday, f => f.Person.DateOfBirth)
        .RuleFor(o => o.CreatedAt, f => f.Date.PastDateOnly(30).ToDateTime(TimeOnly.MinValue))
        .RuleFor(o => o.UpdatedAt, f => DateTime.UtcNow);

    var owners = ownerFaker.Generate(15);
    await ownersCollection.InsertManyAsync(owners);
    Console.WriteLine($"✓ Inserted {owners.Count} owners with validated photos");

    // Generate fake properties (images assigned below after validation)
    var validImagePool = validPropertyImagePool;

    // Generate fake properties (images assigned below after validation)
    var propertyFaker = new Faker<Property>()
        .RuleFor(p => p.Name, f => $"{f.Address.BuildingNumber()} {f.Company.CompanyName()}")
        .RuleFor(p => p.Address, f => f.Address.FullAddress())
        .RuleFor(p => p.Price, f => f.Random.Decimal(50000, 5000000))
        .RuleFor(p => p.CodeInternal, f => f.Random.AlphaNumeric(10).ToUpper())
        .RuleFor(p => p.Year, f => f.Random.Int(1980, 2024))
        .RuleFor(p => p.OwnerId, f => owners[f.Random.Int(0, owners.Count - 1)].Id)
        .RuleFor(p => p.Traces, (f, p) => GenerateFakeTraces(f, p.Id, 5))
        .RuleFor(p => p.CreatedAt, f => f.Date.PastDateOnly(30).ToDateTime(TimeOnly.MinValue))
        .RuleFor(p => p.UpdatedAt, f => DateTime.UtcNow);

    var properties = propertyFaker.Generate(50);

    // Assign at least 3 validated images per property
    var fakerForImages = new Faker();
    foreach (var property in properties)
    {
        property.Images = GenerateFakeImages(fakerForImages, property.Id, 3, validImagePool);
    }

    await propertiesCollection.InsertManyAsync(properties);
    Console.WriteLine($"✓ Inserted {properties.Count} properties with validated images and traces");

    Console.WriteLine("\n✓ Database seeding completed successfully!");
    Console.WriteLine($"✓ Total Owners: {owners.Count}");
    Console.WriteLine($"✓ Total Properties: {properties.Count}");
    Console.WriteLine($"✓ Total Images: {properties.Sum(p => p.Images.Count)}");
    Console.WriteLine($"✓ Total Traces: {properties.Sum(p => p.Traces.Count)}");
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Error: {ex.Message}");
    Console.WriteLine($"Details: {ex.InnerException?.Message}");
    Environment.Exit(1);
}

// Helper functions
static List<PropertyImage> GenerateFakeImages(Faker faker, BsonObjectId propertyId, int count, List<string> validImagePool)
{
    var images = new List<PropertyImage>();

    // Use the validated pool (urls already have size params appended)
    var pool = (validImagePool != null && validImagePool.Count > 0)
        ? new List<string>(validImagePool)
        : new List<string>();

    for (int i = 0; i < count; i++)
    {
        string fileUrl;

        if (pool.Count == 0)
        {
            // Fallback: Picsum (guaranteed valid)
            fileUrl = faker.Image.PicsumUrl(1024, 768);
        }
        else if (pool.Count == 1)
        {
            fileUrl = pool[0];
        }
        else
        {
            var idx = faker.Random.Int(0, pool.Count - 1);
            fileUrl = pool[idx];
            pool.RemoveAt(idx); // favor distinct images per property
        }

        images.Add(new PropertyImage
        {
            PropertyId = propertyId,
            File = fileUrl,
            Enabled = i == 0,
            CreatedAt = faker.Date.PastDateOnly(30).ToDateTime(TimeOnly.MinValue)
        });
    }

    return images;
}

static string GenerateOwnerPhoto(Faker faker, List<string> validOwnerPhotoPool)
{
    // Use the validated pool (urls already have size params appended)
    if (validOwnerPhotoPool != null && validOwnerPhotoPool.Count > 0)
    {
        var idx = faker.Random.Int(0, validOwnerPhotoPool.Count - 1);
        return validOwnerPhotoPool[idx];
    }

    // Fallback: Picsum (guaranteed valid) - use portrait dimensions
    return faker.Image.PicsumUrl(400, 500);
}

static List<PropertyTrace> GenerateFakeTraces(Faker faker, BsonObjectId propertyId, int count)
{
    var traces = new List<PropertyTrace>();
    for (int i = 0; i < count; i++)
    {
        traces.Add(new PropertyTrace
        {
            PropertyId = propertyId,
            DateSale = faker.Date.PastDateOnly(365).ToDateTime(TimeOnly.MinValue),
            Name = faker.Company.CompanyName(),
            Value = faker.Random.Decimal(1000, 100000),
            Tax = faker.Random.Decimal(100, 10000),
            CreatedAt = DateTime.UtcNow
        });
    }
    return traces;
}

static async Task<List<string>> ValidateImagePoolAsync(string poolType)
{
    var rawPool = poolType == "owner"
        ? new[]
        {
            // Professional portraits and headshots for owners
            "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d",
            "https://images.unsplash.com/photo-1438761681033-6461ffad8d80",
            "https://images.unsplash.com/photo-1500648767791-00dcc994a43e",
            "https://images.unsplash.com/photo-1506794778202-cad84cf45f1d",
            "https://images.unsplash.com/photo-1494790108377-be9c29b29330",
            "https://images.unsplash.com/photo-1519085360771-9852ef158ddb",
            "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d",
            "https://images.unsplash.com/photo-1502685087456-2e6757b5e2c7",
            "https://images.unsplash.com/photo-1500295942863-6f3031224c94",
            "https://images.unsplash.com/photo-1529626243465-c722efb45997"
        }
        : new[]
        {
            // Real estate property images
            "https://images.unsplash.com/photo-1600585154340-be6161a56a0c",
            "https://images.unsplash.com/photo-1564013799919-ab600027ffc6",
            "https://images.unsplash.com/photo-1564183346067-c92ff4908409",
            "https://images.unsplash.com/photo-1570129477492-45201fbb1ae4",
            "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267",
            "https://images.unsplash.com/photo-1556909114-f6e7ad7d3136",
            "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688",
            "https://images.unsplash.com/photo-1545324418-cc1a24fef63f",
            "https://images.unsplash.com/photo-1536376072261-38c75010e6c9",
            "https://images.unsplash.com/photo-1522579282177-266895fc4694",
            "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d",
            "https://images.unsplash.com/photo-1508484661434-e66f6961fdf0",
            "https://images.unsplash.com/photo-1511235541756-a01510e01a18",
            "https://images.unsplash.com/photo-1583395838336-acd977cb63a1",
            "https://images.unsplash.com/photo-1506905925346-21bda4d32df4",
            "https://images.unsplash.com/photo-1500382017468-7049fae79edb",
            "https://images.unsplash.com/photo-1469022563149-aa64dbd37dce",
            "https://images.unsplash.com/photo-1600566753086-00f676215e15"
        };

    var handler = new HttpClientHandler()
    {
        AllowAutoRedirect = true
    };

    using var client = new HttpClient(handler)
    {
        Timeout = TimeSpan.FromSeconds(10)
    };

    var valid = new List<string>();
    var dimension = poolType == "owner" ? "400x500" : "1024x768";

    Console.WriteLine($"🔍 Validating curated Unsplash {poolType} images ({dimension})...");
    foreach (var baseUrl in rawPool)
    {
        try
        {
            var queryParams = poolType == "owner" 
                ? "?w=400&h=500&fit=crop" 
                : "?w=1024&h=768&fit=crop";
            var testUrl = baseUrl + queryParams;
            using var req = new HttpRequestMessage(HttpMethod.Get, testUrl);
            using var resp = await client.SendAsync(req, HttpCompletionOption.ResponseHeadersRead);
            if (resp.IsSuccessStatusCode)
            {
                valid.Add(testUrl);
                Console.WriteLine($"  ✅ {poolType} - {testUrl}");
            }
            else
            {
                Console.WriteLine($"  ❌ {(int)resp.StatusCode} {poolType} - {testUrl}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ⚠️ Error checking {poolType} {baseUrl}: {ex.Message}");
        }
    }

    Console.WriteLine($"Validated {poolType} image pool: {valid.Count} valid images found.\n");
    return valid;
}
 