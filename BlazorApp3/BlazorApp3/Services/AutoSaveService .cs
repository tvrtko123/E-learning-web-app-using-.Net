using System;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BlazorApp3.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;

public class AutoSaveService : BackgroundService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<AutoSaveService> _logger;

    public AutoSaveService(IHttpClientFactory httpClientFactory, ILogger<AutoSaveService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();

                // Set up your data to send in the POST request
                var attemptId = 123; // This should be dynamically set based on the test

                // Use a dictionary for dynamic answers
                var answers = new Dictionary<string, string> { { "6", "5" } }; // Example answer data

                var content = new StringContent(JsonConvert.SerializeObject(new { attemptId, answers }),
                    Encoding.UTF8, "application/json");

                var response = await client.PostAsync("https://yourdomain/StudentSTEMTestingActivity/SaveDraftAnswers", content);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Auto-save successful.");
                }
                else
                {
                    _logger.LogError("Auto-save failed with status code: {StatusCode}", response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during auto-save.");
            }

            // Wait for 30 seconds before sending the next request
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
