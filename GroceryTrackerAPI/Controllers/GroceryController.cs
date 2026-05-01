using Microsoft.AspNetCore.Mvc;
using TaskApp.Model;
using TaskApp.Service;

[ApiController]
[Route("api/[controller]")]
public class GroceryController : ControllerBase
{
    private readonly IGroceryService _service;

    public GroceryController(IGroceryService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(GroceryPlanModel model)
    {
        var result = await _service.CreatePlan(model);
        return Ok(result);
    }
}