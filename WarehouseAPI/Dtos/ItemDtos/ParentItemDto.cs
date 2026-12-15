namespace WarehouseAPI.Dtos.ItemDtos
{
    public class ParentItemDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Price { get; set; } 
        public int WarehouseId{ get; set; }

    }
}
