namespace WarehouseAPI.Dtos.ItemDtos
{
    public class ItemDeleteResultDto
    {
        public bool IsSuccess { get; set; }
        public int AffectedRows{ get; set; }
        public int DeletedId { get; set; }
        public string? Error { get; set; } = null;
    }
}
