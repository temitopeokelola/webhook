using Microsoft.AspNetCore.Mvc;
using WebhookApi.Models;
using WebhookApi.Services;

namespace WebhookApi.Controllers;

[ApiController]
[Route("webhooks")]
public class WebhooksController(TransactionService service) : ControllerBase
{
    [HttpPost("transactions")]
    public async Task<IActionResult> Post([FromBody] TransactionRequest request)
    {
        var (response, isNew) = await service.ProcessAsync(request);
        return isNew ? StatusCode(201, response) : Ok(response);
    }
}
