namespace MillionLuxury.Application.DTOs;

public record PropertyImageDto
{
    public string? Id { get; set; }
    public string File { get; set; } = string.Empty;
    public bool Enabled { get; set; } = true;
}
