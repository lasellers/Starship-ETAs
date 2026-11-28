# Starship ETAs

A .NET 10 Windows Forms starter app for a starship arrival dashboard.

## Run

From the repository root:

```powershell
dotnet run --project .\StarshipETAs\StarshipETAs.csproj
```

## App concept

Starship ETAs is a fictional flight-booking-style simulator: choose a starship, choose a celestial destination, and see an estimated one-way travel time based on the destination's distance and the ship's speed. The target list is a recognizable sample for astronomy and science-fiction fans, not an attempt to catalog every known object. Travel times are simplified estimates, not realistic spacecraft trajectories.

## Astronomy target data

The starter catalog is in [`StarshipETAs/Data/astronomy-targets.json`](./StarshipETAs/Data/astronomy-targets.json) and is copied beside the app when it builds. Each object has an `id`, `name`, `type`, `distanceFromEarth` (`value` and `unit`), optional `description`, and a `sourceId`.

## Starship data

The starter starship catalog is in [`StarshipETAs/Data/starships.json`](./StarshipETAs/Data/starships.json). Each ship has an `id`, `name`, `class`, `cruiseSpeedFractionOfLight`, and `description`.

The solar-system ranges were downloaded from NASA/JPL Horizons for **2026-11-26 00:00 UTC** and are in astronomical units (AU); they change with time. Distances for familiar exoplanets were downloaded from the NASA Exoplanet Archive and converted from parsecs to light-years; they use the host-star distance as a close approximation. The additional common stars and deep-sky objects are rounded starter estimates, not a direct catalog download.

Sources:

- [NASA/JPL Horizons API](https://ssd-api.jpl.nasa.gov/doc/horizons.html)
- [NASA Exoplanet Archive](https://exoplanetarchive.ipac.caltech.edu/)
- [NASA/IPAC Extragalactic Database (NED)](https://ned.ipac.caltech.edu/)
- [SIMBAD Astronomical Database](https://simbad.cds.unistra.fr/)