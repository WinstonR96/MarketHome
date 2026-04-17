using Azure;
using MarketHome.Contracts.DTOs.Request;
using MarketHome.Contracts.DTOs.Response;
using MarketHome.Mobile.Page;
using MarketHome.Shared.Config;
using MarketHome.Shared.Helpers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;
using Microsoft.Maui.Controls;
using System.Text;
using System.Text.Json;

namespace MarketHome.Mobile
{
    public partial class MainPage : ContentPage
    {
        private readonly AppConfigMobile config;
        HttpClient _client;
        JsonSerializerOptions _serializerOptions;
        string username = String.Empty;
        string password = String.Empty;

        public MainPage(IOptions<AppConfigMobile> options)
        {
            InitializeComponent();
            activityIndicator.IsRunning = false;
            _client = new HttpClient();
            _serializerOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
            config = options.Value;
            Entry Username = new Entry { Placeholder = "Ingresar Username" };
            Entry Pass = new Entry { Placeholder = "Ingresar Password" };
            Username.TextChanged += OnEntryUsernameTextChanged;
            Username.Completed += OnEntryUsernameCompleted;
            Pass.TextChanged += OnEntryPassTextChanged;
            Pass.Completed += OnEntryPassCompleted;
        }

        private void OnEntryUsernameCompleted(object? sender, EventArgs e)
        {
            username = ((Entry)sender).Text;
        }

        private void OnEntryUsernameTextChanged(object? sender, TextChangedEventArgs e)
        {
            username = Username.Text;
        }

        private void OnEntryPassCompleted(object? sender, EventArgs e)
        {
            password = ((Entry)sender).Text;
        }

        private void OnEntryPassTextChanged(object? sender, TextChangedEventArgs e)
        {
            password = Pass.Text;
        }

        private async void OnLoginClicked(object? sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(username) || String.IsNullOrEmpty(password))
                {
                    IOptions<AppConfigMobile> appSettingsOptions = Options.Create(config);
                    await Navigation.PushAsync(new Home(appSettingsOptions));

                    //await this.DisplayAlert("Advertencia", "Todos los campos son obligatorios", "OK");

                }
                else
                {
                    activityIndicator.IsRunning = true;
                    AuthDTO authDTO = new AuthDTO();
                    authDTO.username = username;
                    authDTO.password = password;
                    RequestEncrypDTO requestEncrypDTO = new RequestEncrypDTO();
                    ResponseDTO<AuthDTO>? response;
                    string dataToJson = JsonSerializer.Serialize<AuthDTO>(authDTO);
                    string dataEncrypt = Utils.Base64Encode(dataToJson);
                    requestEncrypDTO.data = dataEncrypt;
                    string json = JsonSerializer.Serialize<RequestEncrypDTO>(requestEncrypDTO, _serializerOptions);
                    StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                    HttpResponseMessage res = await _client.PostAsync($"{config.ApiURL}v1/Auth/login", content);
                    var jsonString = await res.Content.ReadAsStringAsync();
                    response = JsonSerializer.Deserialize<ResponseDTO<AuthDTO>>(jsonString);
                    activityIndicator.IsRunning = false;
                    if (!response.Success)
                    {
                        await this.DisplayAlert("Advertencia", $"{response.Message}", "OK");
                    }
                    else
                    {
                        IOptions<AppConfigMobile> appSettingsOptions = Options.Create(config);
                        await Navigation.PushAsync(new Home(appSettingsOptions));

                    }
                }
            }
            catch (Exception ex)
            {
                activityIndicator.IsRunning = false;
                await this.DisplayAlert("Advertencia", "Ocurrio un error", "OK");
            }
        }
    }
}
