namespace Orders.Application.Serving;

public class GetOrdersDto
{
    public List<GetOrdersItemDto> Items { get; set; } = [];
}