using System.Net.Http.Json;
using Microsoft.AspNetCore.Components;
using SensorManager.Interface.DTOs.Response;

namespace SensorManager.Interface.Components
{
    public partial class SensorTable : ComponentBase
    {
        [Inject]
        private IHttpClientFactory ClientFactory { get; set; } = default!;

        private MudTable<SensorResponse> Table = null!;

        private string SearchString = string.Empty;

        private async Task<TableData<SensorResponse>> ServerReload(TableState state, CancellationToken cancellationToken)
        {
            var client = ClientFactory.CreateClient("SensorManagerApi");
            var sensors = await client.GetFromJsonAsync<List<SensorResponse>>("api/sensors", cancellationToken) ?? [];

            var filtered = string.IsNullOrWhiteSpace(SearchString)
                ? sensors
                : sensors.Where(s => s.Tag.Contains(SearchString, StringComparison.OrdinalIgnoreCase)).ToList();

            var items = filtered
                .Skip(state.Page * state.PageSize)
                .Take(state.PageSize)
                .ToList();

            return new TableData<SensorResponse>
            {
                TotalItems = filtered.Count,
                Items = items
            };
        }

        private void OnSearch(string searchString)
        {
            SearchString = searchString;

            Table.ReloadServerData();
        }

        private async Task OpenAddSensorDialog()
        {
            var options = new DialogOptions() { 
                CloseButton = true, 
                MaxWidth = MaxWidth.Small, 
                FullWidth = true };
           
            var dialog = await DialogService.ShowAsync<AddSensorDialog>("Insert a new sensor", options);

            var result = await dialog.Result;

            if (result != null && !result.Canceled)
                await Table.ReloadServerData();
        }
    }
}