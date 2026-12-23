using WarehouseProgram.ProgramEntities.Items;

namespace WarehouseAPI.Dtos
{
    public class PaginatedPageResultDto
    {
        public List<Item> Items { get; set; } = new();
        public int TotalPages { get; set; }
    }
}
