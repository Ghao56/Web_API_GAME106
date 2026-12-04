using Gam106School.Common;
using Gam106School.Dtos.TeacherClasses;
using Gam106School.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gam106School.Controllers;

[ApiController]
[Route("api/teacher/classes")]
[Authorize(Roles = Constants.TeacherRole)]
public sealed class TeacherClassesController(ITeacherClassService classService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ClassResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<ClassResponse>>> GetClasses(
        CancellationToken cancellationToken) =>
        Ok(await classService.GetClassesAsync(cancellationToken));

    [HttpPost]
    [ProducesResponseType<ClassResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ClassResponse>> CreateClass(
        CreateClassRequest request,
        CancellationToken cancellationToken)
    {
        var createdClass = await classService.CreateClassAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, createdClass);
    }

    [HttpPut("{classId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateClass(
        int classId,
        UpdateClassRequest request,
        CancellationToken cancellationToken)
    {
        await classService.UpdateClassAsync(classId, request, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{classId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteClass(int classId, CancellationToken cancellationToken)
    {
        await classService.DeleteClassAsync(classId, cancellationToken);
        return NoContent();
    }
}
