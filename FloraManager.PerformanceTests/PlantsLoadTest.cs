using NBomber.CSharp;
using System;
using System.Net.Http;

namespace FloraManager.PerformanceTests
{
    class PlantsLoadTest
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Rozpoczynam testy wydajnościowe NBomber...");

            using var httpClient = new HttpClient();

            var scenario = Scenario.Create("plants_api_scenario", async context =>
            {
                var response = await httpClient.GetAsync("https://localhost:7237/api/plants");

                if (response.IsSuccessStatusCode)
                {
                    return Response.Ok(statusCode: "200", sizeBytes: 500);
                }

                return Response.Fail(statusCode: response.StatusCode.ToString());
            })
            .WithLoadSimulations(
                Simulation.KeepConstant(copies: 50, during: TimeSpan.FromSeconds(10))
            );

            NBomberRunner
                .RegisterScenarios(scenario)
                .WithReportFolder("./nbomber_reports")
                .Run();

            Console.WriteLine("Test zakończony. Naciśnij dowolny klawisz, aby wyjść.");
            Console.ReadKey();
        }
    }
}