using App.Services;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers;

[ApiController]
[Route("api/canals")]
public class CanalsController(CanalService canalService) : ControllerBase {
    [HttpGet]
    public async Task<IActionResult> GetAll() {
        return await canalService.GetAll();
    }

    [HttpGet("{id:int}/emissions")]
    public async Task<IActionResult> GetStreamsByChannelId(int id) {
        return await canalService.GetStreamsByChannelId(id);
    }

    // [HttpPost]
    // public async Task<IActionResult> Create(ItemDTO dto) {
    //     return await canalService.Create(dto);
    // }
    //
    // [HttpDelete("{id:int}")]
    // public async Task<IActionResult> Delete(int id) {
    //     return await canalService.Delete(id);
    // }
}