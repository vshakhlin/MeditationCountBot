using MeditationCountBot.Dto;
using MeditationCountBot.Services;
using Microsoft.AspNetCore.Mvc;

namespace MeditationCountBot.Controllers;

[ApiController]
[Route("api/migration")]
public class MigrateController(IMigrationService migrationService, IDatabaseSaveService saveService) : ControllerBase
{
    [HttpGet("", Name = "Migrate from json to database")]
    public async Task<ActionResult<StatisticDto>> UpdateTotalTimes()
    {
        // var results = await migrationService.MigrateJsonToDatabase();
        var results = migrationService.UpdateTotalTimes();
        return Ok(results);
    }
    
    [HttpGet("times", Name = "Times")]
    public async Task<ActionResult<StatisticDto>> GetTotalTimes()
    {
        // var results = await migrationService.MigrateJsonToDatabase();
        var results = migrationService.GetTotalTimes();
        return Ok(results);
    }
}