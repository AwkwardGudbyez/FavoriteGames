namespace FavoriteGames.DTOs;

public class GameReviewDto
{
    public int Id { get; set; }
    public string ReviewerName { get; set; } = "";
    public int Score { get; set; }
    public string Comment { get; set; } = "";
}