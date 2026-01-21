# SensorManager Solution

Solution developed in .NET 8 for sensor management, composed of a Blazor WebAssembly application, an API, data libraries, services, models, and their respective unit test projects.

## Prerequisites

- **Visual Studio 2022** (version 17.8 or higher)
- **.NET 8 SDK**
- Modern web browser

## Solution Structure

- **SensorManager.Interface**  
  Main application based on Blazor WebAssembly for sensor management.

- **SensorManager.API**  
  RESTful API project that exposes services and operations related to sensors.

- **SensorManager.API.UnitTests**  
  Unit test project for the `SensorManager.API`.

- **SensorManager.Data**  
  Library responsible for data access and management of sensors.

- **SensorManager.Services**  
  Library that implements business logic and application services.

- **SensorManager.Services.UnitTests**  
  Unit test project for the `SensorManager.Services` library.

- **SensorManager.Model**  
  Class library containing the data models used in the solution.

- **SensorManager.Model.UnitTests**  
  Unit test project for `SensorManager.Model`.

## Running the Solution

1. Open the solution in Visual Studio 2022.
2. Select the appropriate startup project:
   - For the web interface, select `SensorManager.Interface`.
   - For the API, select `SensorManager.API`.
3. Run the application with **F5** or the **Start Debugging** button.
4. To run the unit tests, open the **Test** panel and select **Run All Tests**.

---
