using System.Net.Http.Json;
using Microsoft.AspNetCore.Components;
using SensorManager.Interface.DTOs.Request;
using SensorManager.Interface.DTOs.Response;

namespace SensorManager.Interface.Components
{
    public partial class AddSensorDialog : ComponentBase
    {
        [Inject]
        private IHttpClientFactory ClientFactory { get; set; } = default!;

        [CascadingParameter]
        private IMudDialogInstance MudDialog { get; set; } = null!;

        private MudForm AddSensorForm = null!;

        private string? Tag;
        private string? TagError;
        private bool TagHasError;

        private string? Description;
        private string? Type;


        private async Task InsertSensor()
        {
            await AddSensorForm.Validate();
            if (!AddSensorForm.IsValid)
                return;

            var client = ClientFactory.CreateClient("SensorManagerApi");

            var request = new AddSensorRequest
            {
                Tag = Tag!,
                Description = Description
            };

            var response = await client.PostAsJsonAsync($"api/sensors/{Type!.ToLower()}", request);

            if (response.IsSuccessStatusCode)
            {
                MudDialog.Close(DialogResult.Ok(true)); 
                return;
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.UnprocessableEntity)
            {
                var errors = await response.Content.ReadFromJsonAsync<List<ValidationResultResponse>>();
                var tagError = errors?.FirstOrDefault(e => e.MemberNames.Contains("Tag"));
                if (tagError != null)
                {
                    TagError = tagError.ErrorMessage;
                    TagHasError = true;
                    StateHasChanged();
                }
            }
        }
    }
}