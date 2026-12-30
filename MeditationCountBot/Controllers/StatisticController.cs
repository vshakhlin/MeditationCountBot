using MeditationCountBot.Dto;
using MeditationCountBot.Services.Statistic;
using Microsoft.AspNetCore.Mvc;

namespace MeditationCountBot.Controllers;

[ApiController]
[Route("api/statistic")]
public class StatisticController(IStatisticService statisticService) : ControllerBase
{
    [HttpGet("user/{userId}/start/{periodStart}/end/{periodEnd}", Name = "Get user statistics")]
    public async Task<ActionResult<StatisticDto>> StatisticForUser([FromRoute] long userId, [FromRoute] DateTime periodStart, DateTime periodEnd)
    {
        var results = await statisticService.UserStatistic(userId, periodStart, periodEnd);
        return Ok(results);
    }
}