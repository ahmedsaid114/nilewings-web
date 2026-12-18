global using NileWings.Models;
global using NileWings.ViewModels;
global using NileWings.Utilities;
global using NileWings.Utilities.DataInitializer;
global using NileWings.Data;
global using NileWings.Repositories;

// The airline's Route entity collides with Microsoft.AspNetCore.Routing.Route, which the Web SDK
// imports globally.
global using Route = NileWings.Models.Route;
