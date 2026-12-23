using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TextTemplating;
using WarehouseAPI.Dtos;
using WarehouseAPI.Dtos.ItemDtos;
using WarehouseAPI.Dtos.ItemDtos.ElectronicItemDtos;
using WarehouseAPI.Dtos.ItemDtos.FoodItemDtos;
using WarehouseAPI.Dtos.ItemDtos.FurnitureItemDtos;
using WarehouseProgram.ProgramEntities.Items;
using WarehouseProgram.ProgramEntities.Users;
using WarehouseProgram.ProgramRepositories;

namespace WarehouseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ItemController(IItemRepository itemRespository) : ControllerBase
    {
        private readonly IItemRepository _itemRespository = itemRespository;

        [HttpGet("id")]
        public async Task<ActionResult<Item>> GetItemAsync(int id)
        {
            var item = await _itemRespository.GetItemByIdAsync(id);
            if (item is null)
            {
                return NotFound("Item with the given ID was not found.");
            }
            return item;
        }

        [HttpPost("items")]
        public async Task<ActionResult<Item?>> AddItem(Item item)
        {
            try
            {
                Item addedItem = await _itemRespository.AddItemAsync(item);

                return Ok(addedItem);

            }
            catch(Exception ex)
            {
                throw;
            }
        }


        [HttpPost("electronic-item")]
        public async Task<ActionResult<ItemResponseDto>> AddElectronicItem(ElectronicItemDto electronicItemDto)
        {
            try
            {
                var item = new ElectronicItem
                {
                    ItemTitle = electronicItemDto.Title,
                    ItemDescription = electronicItemDto.Description,
                    ItemPrice = electronicItemDto.Price,
                    ItemType = "Electronic",
                    WarehouseId = electronicItemDto.WarehouseId,
                    StoreId = null,
                    ItemWarranty = electronicItemDto.Warranty,
                };
                var result = await _itemRespository.AddItemAsync(item);
                if (result is not null)
                {
                    return Ok(ItemToItemResponseDto(result));
                }
                return BadRequest("Ooooops");
            }
            catch (DbUpdateException ex)
            {
                return NotFound("No warehouse with the given id was found");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }
            
        }
        [HttpPost("food-item")]
        public async Task<ActionResult<ItemResponseDto>> AddFoodItem(FoodItemDto foodItemDto)
        {
            try
            {
                var item = new FoodProductItem
                {
                    ItemTitle = foodItemDto.Title,
                    ItemDescription = foodItemDto.Description,
                    ItemPrice = foodItemDto.Price,
                    ItemType = "Food",
                    WarehouseId = foodItemDto.WarehouseId,
                    StoreId = null,
                    Ingredients = foodItemDto.Ingredients,
                    ExpirationDate = foodItemDto.Expiration
                };
                var result = await _itemRespository.AddItemAsync(item);
                if (result is not null)
                {
                    return Ok(ItemToItemResponseDto(result));
                }
                return BadRequest("Ooooops");
            }
            catch (DbUpdateException)
            {
                return NotFound("No warehouse with the given id was found");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }
        }

        [HttpPost("furniture-item")]
        public async Task<ActionResult<ItemResponseDto>> AddFurnitureItem(FurnitureItemDto furnitureItemDto)
        {
            try
            {
                var item = new FurnitureItem
                {
                    ItemTitle = furnitureItemDto.Title,
                    ItemDescription = furnitureItemDto.Description,
                    ItemPrice = furnitureItemDto.Price,
                    ItemType = "Furniture",
                    WarehouseId = furnitureItemDto.WarehouseId,
                    StoreId = null,
                    FurnitureWidth = furnitureItemDto.FurnitureWidth,
                    FurnitureHeight = furnitureItemDto.FurnitureHeight,
                    FurnitureDepth = furnitureItemDto.FurnitureDepth
                };
                var result = await _itemRespository.AddItemAsync(item);
                if (result is not null)
                {
                    return Ok(ItemToItemResponseDto(result));
                }
                return BadRequest("Ooooops");
            }
            catch (DbUpdateException ex)
            {
                return NotFound("No warehouse with the given id was found");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }
        }

        [HttpDelete("delete/id")]
        public async Task<ActionResult<ItemDeleteResultDto>> DeleteItemAsync(int id)
        {
            var result = new ItemDeleteResultDto();
            //int affectedRows = 0;

            try
            {
                (EntityState state, int rows) = await _itemRespository.DeleteItemAsync(id);
                result = new ItemDeleteResultDto
                {
                    IsSuccess = rows > 0,
                    AffectedRows = rows,
                    DeletedId = id,
                    Error = state is EntityState.Unchanged ? "No item with the given id was found" : ""
                };
                if (!string.IsNullOrEmpty(result.Error)) return NotFound(result);
            }
            catch (Exception ex)
            {
                result = new ItemDeleteResultDto
                {
                    IsSuccess = false,
                    AffectedRows = 0,
                    DeletedId = id,
                    Error = ex.InnerException?.Message ?? ex.Message
                };
                return BadRequest(result);
            }

             return Ok(result);
        }
        private ItemResponseDto ItemToItemResponseDto(Item item)
        {
            return new ItemResponseDto
            {
                ItemId = item.ItemId,
                ItemTitle = item.ItemTitle,
                WarehouseId = item.WarehouseId,
                StoreId = item.StoreId
            };
        }
        
        [HttpGet("items")]
        public async Task<ActionResult> PaginatedItemsPage(int page, int pageSize, int? warehouseId, int? id, int? minPrice, int? maxPrice)
        {
            if (page < 1) page = 1;
            if (pageSize < 5) pageSize = 5;

            List<Item>? items = null;
            if(warehouseId is int itemId)
                 items = await itemRespository.GetItemsByWarehouseIdAsync(itemId);
            
            if (items is not null)
            {
                if (id is int Id)
                {
                    //var item = items.FirstOrDefault(item => item.ItemId == Id);
                    //items = new List<Item>();
                    ////items.Add(item);
                    items = items.Where(item => item.ItemId == Id).ToList();
                }
                if (minPrice is int minP)
                {
                    items = items.Where(item => item.ItemPrice >= minP).ToList();
                }
                if (maxPrice is int maxP)
                {
                    items = items.Where(item => item.ItemPrice <= maxP).ToList();
                }

                int totalItems = items.Count;
                int totalPages = (int)Math.Ceiling((decimal)totalItems / pageSize);
                return Ok(
                    new PaginatedPageResultDto
                    {
                        Items = items.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
                        TotalPages = totalPages
                    }
                );
            }
            else return BadRequest();
        }
    }
}
