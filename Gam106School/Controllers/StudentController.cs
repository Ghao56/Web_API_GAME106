using Gam106School.Common;
using Gam106School.Dtos.Students;
using Gam106School.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gam106School.Controllers;

[ApiController]
[Route("api/student")]
[Authorize(Roles = Constants.StudentRole)]
public sealed class StudentController(IStudentService studentService) : ControllerBase
{
    [HttpGet("class")]
    [ProducesResponseType<StudentClassResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudentClassResponse>> GetClass(CancellationToken cancellationToken) =>
        Ok(await studentService.GetClassAsync(cancellationToken));

    [HttpGet("classmates")]
    [ProducesResponseType<IReadOnlyList<ClassmateResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<ClassmateResponse>>> GetClassmates(
        CancellationToken cancellationToken) =>
        Ok(await studentService.GetClassmatesAsync(cancellationToken));
}
