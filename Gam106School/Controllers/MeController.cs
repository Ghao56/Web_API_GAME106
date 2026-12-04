using Gam106School.Dtos.Account;
using Gam106School.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gam106School.Controllers;

[ApiController]
[Authorize]
[Route("api/me")]
public sealed class MeController(IAccountService accountService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<TeacherProfileResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<StudentProfileResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<MeResponse>> GetProfile(CancellationToken cancellationToken) =>
        Ok(await accountService.GetProfileAsync(cancellationToken));

    [HttpPut("password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        await accountService.ChangePasswordAsync(request, cancellationToken);
        return NoContent();
    }
}
