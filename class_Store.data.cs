using System.Collections.Generic;

public class Store
{
    public string Company { get; set; } = "";
    public string Location { get; set; } = "";
    public string Address { get; set; } = "";
    public double DistanceFromHome { get; set; }
}

public class StoreCatalog
{
    public List<Store> Stores { get; } = new()
    {
        new()
        {
            Company = "HarrisTeeter",
            Location = "Friendly Center",
            Address = "3330 W Friendly Ave, Greensboro, NC 27410"
        },
        new()
        {
            Company = "Target",
            Location = "Wendover Place",
            Address = "1212 Bridford Pkwy, Greensboro, NC 27407"
        },
        new()
        {
            Company = "PetSmart",
            Location = "Bridford Pkwy",
            Address = "1206 Bridford Pkwy, Greensboro, NC 27407"
        },
        new()
        {
            Company = "HarrisTeeter",
            Location = "Lawndale Crossing",
            Address = "2639 Lawndale Dr, Greensboro, NC 27408"
        },
        new()
        {
            Company = "Target",
            Location = "Lawndale Crossing",
            Address = "2701 Lawndale Dr, Greensboro, NC 27408"
        },
        new()
        {
            Company = "PetSmart",
            Location = "Lawndale Crossing",
            Address = "2641 Lawndale Dr, Greensboro, NC 27408"
        },
        new()
        {
            Company = "HarrisTeeter",
            Location = "New Garden Rd",
            Address = "1605 New Garden Rd, Greensboro, NC 27410"
        },
        new()
        {
            Company = "Target",
            Location = "New Garden Rd",
            Address = "1628 Highwoods Blvd, Greensboro, NC 27410"
        },
        new()
        {
            Company = "Lowes food",
            Location = "New Garden Rd",
            Address = "1581 New Garden Rd, Greensboro, NC 27410"
        },
        new()
        {
            Company = "HarrisTeeter",
            Location = "Battleground Ave",
            Address = "4010 Battleground Ave, Greensboro, NC 27410"
        },
        new()
        {
            Company = "Lowes",
            Location = "Battleground Ave",
            Address = "3001 Battleground Ave, Greensboro, NC 27408"
        },
        new()
        {
            Company = "HarrisTeeter",
            Location = "Gate City Blvd",
            Address = "5710 W Gate City Blvd Ste W, Greensboro, NC 27407"
        }
    };
}