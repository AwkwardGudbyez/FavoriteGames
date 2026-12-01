using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using FavoriteGames.Models;
using FavoriteGames.Web.Data;

namespace FavoriteGames.Controllers;

[ApiController]
[Route("api/Games")]
public class GamesApiController : ControllerBase
{
    private readonly GameContext _context;

    public GamesApiController(GameContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetGames()
    {
        var games = await _context.Games.ToListAsync();

        return Ok(games);
    }
}