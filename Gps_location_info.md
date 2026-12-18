# Type Behavior

## Location Properties

- `Address` (`string`): A manually entered address.
- `Latitude` (`double`): A GPS latitude coordinate.
- `Longitude` (`double`): A GPS longitude coordinate.
- **GPS API:** Retrieves location information from a device or service.

## Getting Started

For a Shipt location and distance-tracking system, start with these properties:

```csharp
public string Address { get; set; } = "";
public double Latitude { get; set; }
public double Longitude { get; set; }

**Highwoods Blvd** is location alias New Garden Rd 

**Northline Ave** is location alias East Friendly Center
**Grandover village** is location alias W Gate City blvd 
## Location Aliases

- **Highwoods Blvd**: New Garden Rd
- **Northline Ave**: East Friendly Center
- **W Gate City Blvd**:Grandover Village 

## Location TrackingTrack GPS coordinates, calculate distances between locations, and associate saved addresses with location aliases.

- **Current Location**: Device-reported latitude and longitude.
- **Destination**: Delivery address or saved location alias.
- **Distance**: Calculated distance between two GPS coordinates.
- **Location History**: Previously recorded locations and timestamps.   


