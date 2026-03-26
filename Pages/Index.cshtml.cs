using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SREAgentSampleApp.Pages;

public class IndexModel : PageModel
{
    public string Environment { get; private set; } = "Unknown";
    public string MachineName { get; private set; } = "Unknown";
    public string AppVersion { get; private set; } = "1.0.0";

    public void OnGet()
    {
        Environment = System.Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
        MachineName = System.Environment.MachineName;
    }
}
