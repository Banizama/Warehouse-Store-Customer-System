namespace WarehouseAPI.Dtos.ItemDtos.FoodItemDtos
{
    public class FoodItemDto : ParentItemDto
    {
        public string Ingredients { get; set; } = string.Empty;
        public DateTime Expiration { get; set; }
    }
}
