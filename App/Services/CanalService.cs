using App.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace App.Services;

/// <summary>Example service: builds the whole response (status code + body). Controllers only delegate.</summary>
public class CanalService(StreamingContext context) {
    public async Task<IActionResult> GetAll() {
        return new OkObjectResult(await context.Canals.ToListAsync());
    }

    // public async Task<IActionResult> Create(ItemDTO dto) {
    //     if (!Enum.TryParse(dto.Category, true, out Category category) || !Enum.IsDefined(category))
    //         return new BadRequestObjectResult($"Category {dto.Category} doesn't exist");
    //
    //     if (await context.Items.AnyAsync(item => item.Name == dto.Name))
    //         return new ConflictObjectResult($"{dto.Name} already exists");
    //
    //     var newItem = new Item {
    //         Name = dto.Name,
    //         Price = dto.Price,
    //         Category = category
    //     };
    //
    //     context.Items.Add(newItem);
    //     await context.SaveChangesAsync();
    //
    //     return new ObjectResult(newItem) { StatusCode = StatusCodes.Status201Created };
    // }
    //
    // public async Task<IActionResult> Delete(int id) {
    //     var item = await context.Items.FindAsync(id);
    //     if (item == null) return new NotFoundObjectResult($"Item {id} doesn't exist");
    //
    //     context.Items.Remove(item);
    //     await context.SaveChangesAsync();
    //
    //     return new NoContentResult();
    // }
    public async Task<IActionResult> GetStreamsByChannelId(int id) {
        var channel = await context.Canals.FindAsync(id);
        if (channel == null) return new NotFoundObjectResult("Couldn't find channel with provided id");

        var streams = channel.Emissions.OrderByDescending(e => e.DataInici).ToList();

        return new OkObjectResult(streams);
    }
}