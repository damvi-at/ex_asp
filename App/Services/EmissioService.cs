using App.Data;
using App.DTOs;
using App.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace App.Services;

public class EmissioService(StreamingContext context) {
    public async Task<IActionResult> GetAll() {
        return new OkObjectResult(await context.Canals.ToListAsync());
    }

    public async Task<IActionResult> GetStreamsByCategoryAndMinViewers(string categoryString, int minViewers) {
        if (!Enum.TryParse(categoryString, true, out Categoria category) || !Enum.IsDefined(category))
            return new BadRequestObjectResult("Provided category doesn't exist"); // 400

        var streams =
            await context.Emissions.Where(emissio => emissio.Categoria == category && emissio.Espectadors >= minViewers)
                .OrderByDescending(emissio => emissio.Espectadors)
                .ToListAsync();

        return new OkObjectResult(streams);
    }

    public async Task<IActionResult> Create(EmissioDTO dto) {
        if (!Enum.TryParse(dto.Categoria, true, out Categoria category) || !Enum.IsDefined(category))
            return new BadRequestObjectResult("Provided category doesn't exist"); // 400

        var channel = await context.Canals.FindAsync(dto.CanalId);
        if (channel == null) return new NotFoundObjectResult("Provided channel ID doesn't exist");

        if (channel.Emissions.Any(e => e.EnDirecte))
            return new ConflictObjectResult("Channel already has a live stream");

        var newStream = new Emissio {
            Titol = dto.Titol, Categoria = category, DuradaMinuts = dto.DuradaMinuts, Canal = channel, EnDirecte = true
        };

        context.Emissions.Add(newStream);
        await context.SaveChangesAsync();

        return new ObjectResult(newStream) { StatusCode = 201 };
    }

    public async Task<IActionResult> Finish(int id, int viewers) {
        var stream = await context.Emissions.FindAsync(id);
        if (stream == null) return new NotFoundObjectResult("Provided stream ID doesn't exist");

        if (viewers < 0) return new BadRequestObjectResult("Viewer count cannot be negative");

        if (!stream.EnDirecte) return new ConflictObjectResult("Provided stream is not live");

        stream.EnDirecte = false;
        stream.Espectadors = viewers;
        stream.Canal.Seguidors += viewers / 10;

        await context.SaveChangesAsync();

        return new OkObjectResult($"Stream finished successfully! Channel followers: {stream.Canal.Seguidors}");
    }

    public async Task<IActionResult> Delete(int id) {
        var stream = await context.Emissions.FindAsync(id);
        if (stream == null) return new NotFoundObjectResult("Provided stream ID doesn't exist");

        if (stream.EnDirecte) return new ConflictObjectResult("Provided stream cannot be live");

        context.Emissions.Remove(stream);
        await context.SaveChangesAsync();

        return new NoContentResult();
    }
}