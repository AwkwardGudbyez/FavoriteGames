namespace FavoriteGames.DTOs;

public class GameDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Genre { get; set; } = "";
    public string Developer { get; set; } = "";
    public int YearReleased { get; set; }
    public int? Rating { get; set; }

    public List<GameReviewDto> Reviews { get; set; } = new();
}