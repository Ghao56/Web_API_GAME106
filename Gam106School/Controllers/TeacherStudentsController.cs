using Gam106School.Common;
using Gam106School.Dtos.TeacherStudents;
using Gam106School.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gam106School.Controllers;

[ApiController]
[Route("api/teacher")]
[Authorize(Roles = Constants.TeacherRole)]
public sealed class TeacherStudentsController(ITeacherStudentService studentService) : ControllerBase
{
    [HttpGet("classes/{classId:int}/students")]
    [ProducesResponseType<IReadOnlyList<StudentResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<StudentResponse>>> GetStudents(
        int classId,
        [FromQuery] string? keyword,
        CancellationToken cancellationToken) =>
        Ok(await studentService.GetStudentsAsync(classId, keyword, cancellationToken));

    [HttpPost("classes/{classId:int}/students")]
    [ProducesResponseType<StudentResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StudentResponse>> CreateStudent(
        int classId,
        CreateStudentRequest request,
        CancellationToken cancellationToken)
    {
        var createdStudent = await studentService.CreateStudentAsync(classId, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, createdStudent);
    }

    [HttpPut("students/{studentId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStudent(
        int studentId,
        UpdateStudentRequest request,
        CancellationToken cancellationToken)
    {
        await studentService.UpdateStudentAsync(studentId, request, cancellationToken);
        return NoContent();
    }

    [HttpPut("students/{studentId:int}/class")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangeClass(
        int studentId,
        ChangeClassRequest request,
        CancellationToken cancellationToken)
    {
        await studentService.ChangeClassAsync(studentId, request, cancellationToken);
        return NoContent();
    }

    [HttpDelete("students/{studentId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteStudent(int studentId, CancellationToken cancellationToken)
    {
        await studentService.DeleteStudentAsync(studentId, cancellationToken);
        return NoContent();
    }

    [HttpPost("students/{studentId:int}/reset-password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ResetPassword(int studentId, CancellationToken cancellationToken)
    {
        await studentService.ResetPasswordAsync(studentId, cancellationToken);
        return NoContent();
    }
}
