using System;
using System.Collections.Generic;

namespace ShiptData
{
    public class Store
    {
        public int Id { get; set; }
        public List<string> Company { get; set; } = new List<string>
        {
        "Target",
        "HarrisTeeter" ,
        "PetSmart",
        "Michaels",
        "Lowes",
        "Lowes food",
        "CVS",
        };
        public List<string> Location { get; set; } = new List<String>
        {
        "Friendly Center",
        "Wendover Place",
        "Bridford Pkwy",
        "Lawndale Crossing",
        "New Garden Rd",
        "Grandover Village",
        "E Cornwallace",
        "Battleground Ave"
        };
        public string Address { get; set; } = new list<string>
        {
        "3330 W Friendly Ave, Greensboro, NC 27410",
        "2639 Lawndale Dr, Greensboro, NC 27408",
        "3330 W Friendly Ave, Greensboro, NC 27410",
        "1212 Bridford Pkwy, Greensboro, NC 27407",
        "2641 Lawndale Dr, Greensboro, NC 27408",
        "2701 Lawndale Dr, Greensboro, NC 27408",
        "1605 New Garden Rd, Greensboro, NC 27410",
        "1628 Highwoods Blvd, Greensboro, NC 27410",
        "1581 New Garden Rd, Greensboro, NC 27410",
        "4010 Battleground Ave Greensboro, NC 27410",
        "3001 Battleground Ave, Greensboro, NC 27408",
        "5710 W Gate City Blvd Ste W, Greensboro, NC 27407",
        "1206 Bridford Pkwy, Greensboro, NC 27407",
        "6029 W Gate City Blvd, Greensboro, NC 27407",
        "3703 Lawndale Dr, Greensboro, NC 27455", "2998 Northline Ave, Greensboro, NC 27408","3701 W Gate City Blvd, Greensboro, NC 27407",
        "3001 Battleground Ave, Greensboro, NC 27408",
    };
        public double DistanceFromHome { get; set; }
    }

    public class Distance
    {
        public int FromStoreId { get; set; }
        public int ToStoreId { get; set; }
        public double Miles { get; set; }
    }

    public class TimeRecord
    {
        public int FromStoreId { get; set; }
        public int ToStoreId { get; set; }
        public double Minutes { get; set; }
    }
}