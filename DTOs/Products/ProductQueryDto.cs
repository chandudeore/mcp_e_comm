public class ProductQueryDto
{
    public int Page { get; set; } = 1;
    public int Limit { get; set; } = 6;
    public string? Category { get; set; }
    public string? Search { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? SortBy { get; set; } = "id";
    public string? Order { get; set; } = "DESC";
}