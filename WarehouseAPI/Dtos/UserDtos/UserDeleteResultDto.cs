namespace WarehouseAPI.Dtos.UserDtos
{
    public class UserDeleteResultDto
    {
        public bool IsSuccess { get; set; }
        public int AffectedRows { get; set; }
        public int DeletedId { get; set; }
        public string? Error { get; set; } = null;
    }
}
