using App.DTOs;
using App.Services;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers;

[ApiController]
[Route("api/emissions")]
public class EmissionsController(EmissioService emissioService) : ControllerBase {
    [HttpGet("categoria/{categoria}/{minEspectadors:int}")]
    public async Task<IActionResult> GetStreamsByCategoryAndMinViewers(string categoria, int minEspectadors) {
        return await emissioService.GetStreamsByCategoryAndMinViewers(categoria, minEspectadors);
    }

    [HttpPost]
    public async Task<IActionResult> Create(EmissioDTO dto) {
        return await emissioService.Create(dto);
    }

    [HttpPut("{id:int}/finalitza/{espectadors:int}")]
    public async Task<IActionResult> Finish(int id, int espectadors) {
        return await emissioService.Finish(id, espectadors);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) {
        return await emissioService.Delete(id);
    }
}