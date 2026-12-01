using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using FavoriteGames.Models;
using FavoriteGames.Web.Data;
using FavoriteGames.DTOs;

namespace FavoriteGames.Controllers;

[ApiController]
[Route("api/Games")]
[Authorize(Roles = "GameAdmin")]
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

    [HttpPost]
    public async Task<IActionResult> CreateGame(CreateGameDto input)
    {
        var game = new Game
        {
            Name = input.Name,
            Genre = input.Genre,
            Developer = input.Developer,
            YearReleased = input.YearReleased,
            Rating = input.Rating
        };

        _context.Games.Add(game);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetGame),
            new { id = game.Id },
            ToDto(game)
        );
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteGame(int id)
    {
        var game = await _context.Games.FindAsync(id);

        if (game == null)
        {
            return NotFound();
        }

        _context.Games.Remove(game);
        await _context.SaveChangesAsync();

        return NoContent();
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