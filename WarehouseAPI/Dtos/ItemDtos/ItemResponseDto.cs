namespace WarehouseAPI.Dtos.ItemDtos
{
    public class ItemResponseDto
    {
        public int ItemId{ get; set; }
        public string ItemTitle { get; set; } = string.Empty;
        public int WarehouseId { get; set; }
        public int? StoreId { get; set; }
    }
}
