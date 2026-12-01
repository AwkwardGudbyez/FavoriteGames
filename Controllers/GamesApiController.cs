using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using FavoriteGames.Models;
using FavoriteGames.Web.Data;
using FavoriteGames.DTOs;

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

        return Ok(games.Select(ToDto).ToList());
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetGame(int id)
    {
        var game = await _context.Games
            .Include(g => g.Reviews)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (game == null)
        {
            return NotFound();
        }

        return Ok(ToDto(game));
    }

    private static GameDto ToDto(Game game)
    {
        return new GameDto
        {
            Id = game.Id,
            Name = game.Name,
            Genre = game.Genre,
            Developer = game.Developer,
            YearReleased = game.YearReleased,
            Rating = game.Rating,

            Reviews = game.Reviews.Select(r => new GameReviewDto
            {
                Id = r.Id,
                ReviewerName = r.ReviewerName,
                Score = r.Score,
                Comment = r.Comment
            }).ToList()
        };
    }
}