namespace BirthdayMaster.Application.DTOs;

public class GiftIdeaDto
{
    public Guid Id { get; set; }
    public Guid PersonId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? EstimatedPrice { get; set; }
    public string? Link { get; set; }
    public bool IsPurchased { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class CreateGiftIdeaRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? EstimatedPrice { get; set; }
    public string? Link { get; set; }
    public bool IsPurchased { get; set; }
}

public class UpdateGiftIdeaRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? EstimatedPrice { get; set; }
    public string? Link { get; set; }
    public bool IsPurchased { get; set; }
}
