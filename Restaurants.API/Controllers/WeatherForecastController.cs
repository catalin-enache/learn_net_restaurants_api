using Microsoft.AspNetCore.Mvc;

namespace Restaurants.API.Controllers;

public sealed record TemperatureRequest(int Min, int Max);

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private readonly ILogger<WeatherForecastController> _logger;
    private readonly IWeatherForecastService _weatherForecastService;

    public WeatherForecastController(
        ILogger<WeatherForecastController> logger, 
        IWeatherForecastService weatherForecastService
    )
    {
        _logger = logger;
        _weatherForecastService = weatherForecastService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<WeatherForecast>> Get()
    {
        var result = _weatherForecastService.Get();
        return Ok(result);
    }
    
    [HttpPost("generate")]
    public ActionResult<IEnumerable<WeatherForecast>> Generate(
        [FromQuery]int count,
        [FromBody] TemperatureRequest req)
    {
        if (count <= 0) return BadRequest("'count' must be greater than 0.");
        if (req.Min >= req.Max) return BadRequest("'min' must be less than 'max'.");
        var result = _weatherForecastService.Get(count, req.Min, req.Max);
        return Ok(result);
    }
}
