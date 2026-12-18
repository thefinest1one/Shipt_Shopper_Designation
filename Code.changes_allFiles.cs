// I reviewed Namespace_Filemanagement.cs, class_Store.data.cs, and locationsDetails.cs. I can't write to the files in this session, but here’s how to connect file actions to your StoreCatalog.

//Namespace_Filemanagement.cs, add AppendToFile and use WriteToFile to replace content. The methods below throw file errors instead of hiding them:



public void CreateFile(string filePath)
{
    string fullPath = Path.GetFullPath(filePath);
    string? directory = Path.GetDirectoryName(fullPath);

    if (directory is not null)
        Directory.CreateDirectory(directory);

    if (!File.Exists(fullPath))
    {
        using FileStream fs = File.Create(fullPath);
    }
}

public void WriteToFile(string filePath, string content)
{
    string fullPath = Path.GetFullPath(filePath);
    string? directory = Path.GetDirectoryName(fullPath);

    if (directory is not null)
        Directory.CreateDirectory(directory);

    File.WriteAllText(fullPath, content);
}

public void AppendToFile(string filePath, string content)
{
    string fullPath = Path.GetFullPath(filePath);
    string? directory = Path.GetDirectoryName(fullPath);

    if (directory is not null)
        Directory.CreateDirectory(directory);

    File.AppendAllText(fullPath, content);
}

public string ReadFromFile(string filePath)
{
    return File.ReadAllText(filePath);
}

//class_Store.data.cs, add a method to save the StoreCatalog to a file:

//In class_Store.data.cs, add these using directives:
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Text.Json;
    using FileManagement;public void SaveStoreCatalog(string filePath)
    {
        string json = JsonSerializer.Serialize(StoreCatalog, new JsonSerializerOptions { WriteIndented = true });
        var fileManager = new Namespace_Filemanagement();
        fileManager.WriteToFile(filePath, json);
    }public void LoadStoreCatalog(string filePath)
    {
        var fileManager = new Namespace_Filemanagement();
        string json = fileManager.ReadFromFile(filePath);
        StoreCatalog = JsonSerializer.Deserialize < decltype(StoreCatalog) > (json) ?? throw new InvalidDataException("Invalid catalog data.");
    }
}; 

// Inside StoreCatalog, change Stores to have a private setter, keeping its current store initializer:

public List<Store> Stores { get; private set; } = new()
{
    // Keep your existing Store entries here.
};



//Then add these members inside StoreCatalog. They load and save the entire collection as JSON; Add rewrites the JSON after adding a store, rather than appending raw text (which would corrupt the JSON

private readonly FileHandler _fileHandler = new();
private readonly string _filePath = Path.Combine(
    AppContext.BaseDirectory, "data", "stores.json");
private readonly JsonSerializerOptions _jsonOptions = new()
{
    WriteIndented = true
};
private bool _loaded;

public void Load()
{
    if (!File.Exists(_filePath))
    {
        Save(); // First run: persist the stores already in the initializer.
        return;
    }

    Stores = JsonSerializer.Deserialize<List<Store>>(
        _fileHandler.ReadFromFile(_filePath), _jsonOptions)
        ?? throw new InvalidDataException("The store data file contains no valid store list.");

    _loaded = true;
}

public void Save()
{
    string json = JsonSerializer.Serialize(Stores, _jsonOptions);
    _fileHandler.WriteToFile(_filePath, json);
    _loaded = true;
}

public void Add(Store store)
{
    ArgumentNullException.ThrowIfNull(store);
    EnsureLoaded();
    Stores.Add(store);
    Save();
}

public Store? FindByAddress(string address)
{
    EnsureLoaded();
    return Stores.FirstOrDefault(store =>
        string.Equals(store.Address, address, StringComparison.OrdinalIgnoreCase));
}

public List<Store> FindByCompany(string company)
{
    EnsureLoaded();
    return Stores.Where(store =>
        string.Equals(store.Company, company, StringComparison.OrdinalIgnoreCase))
        .ToList();
}

public List<Store> FindByLocation(string location)
{
    EnsureLoaded();
    return Stores.Where(store =>
        string.Equals(store.Location, location, StringComparison.OrdinalIgnoreCase))
        .ToList();
}

public bool UpdateAddress(string currentAddress, string newAddress)
{
    EnsureLoaded();

    Store? store = FindByAddress(currentAddress);
    if (store is null)
        return false;

    store.Address = newAddress;
    Save();
    return true;
}

private void EnsureLoaded()
{
    if (!_loaded)
        Load();
}

// Use catalog.Add(...) to add a store, catalog.UpdateAddress(...) to change one, and FindByCompany, FindByLocation, or FindByAddress to retrieve records. Avoid using AppendToFile on stores.json; it's for plain-text files, not serialized collections. 

// Your DistanceFromHome value can be saved with each store, but it can't be calculated from street addresses alone. For that, you'll need coordinates for your home and each store, or a routing/geocoding service. I also couldn't run a build because no .csproj file was present in the workspace

