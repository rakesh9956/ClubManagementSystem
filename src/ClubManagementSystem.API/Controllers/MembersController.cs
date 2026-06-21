using ClubManagementSystem.Application.DTOs.Members;
using ClubManagementSystem.Application.Interfaces;
using ClubManagementSystem.Domain.Enums;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ClubManagementSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController(
    IMemberService memberService,
    IValidator<CreateMemberDto> createValidator,
    IValidator<UpdateMemberDto> updateValidator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] MemberStatus? status = null,
        [FromQuery] MembershipType? membershipType = null,
        CancellationToken cancellationToken = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        var result = await memberService.GetPagedAsync(page, pageSize, search, status, membershipType, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        var member = await memberService.GetByIdAsync(id, cancellationToken);
        return member is null ? NotFound(new { message = "Member not found." }) : Ok(member);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMemberDto dto, CancellationToken cancellationToken = default)
    {
        var validation = await createValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));

        try
        {
            var member = await memberService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = member.Id }, member);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateMemberDto dto, CancellationToken cancellationToken = default)
    {
        var validation = await updateValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));

        try
        {
            var member = await memberService.UpdateAsync(id, dto, cancellationToken);
            return member is null ? NotFound(new { message = "Member not found." }) : Ok(member);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
    {
        var deleted = await memberService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound(new { message = "Member not found." });
    }
}
