using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductsApi.Application.DTOs;

namespace ProductsApi.Api.Controllers;

/// <summary>
/// Health check endpoint — publicly accessible.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class HealthController : ControllerBase
{
    /// <summary>
    /// Returns the health status of the API.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        var response = ApiResponse<object>.SuccessResponse(new
        {
            Status = "Healthy",
            Timestamp = DateTime.UtcNow
        });

        return Ok(response);
    }
}
