using LeaveManagement.Application.DTOs;
using LeaveManagement.Application.Interfaces;
using LeaveManagement.Application.Validators;
using LeaveManagement.Domain.Entities.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeavesController : ControllerBase
    {
        private readonly CreateLeaveRequestDtoValidator _createLeaveRequestDtoValidator;
        private readonly ILeaveRequestService _leaveService;

        public LeavesController(CreateLeaveRequestDtoValidator createLeaveRequestDtoValidator, ILeaveRequestService leaveService)
        {
            _createLeaveRequestDtoValidator = createLeaveRequestDtoValidator;
            _leaveService = leaveService;
        }

        [HttpPost]
        [Authorize(Roles = "Employee,Manager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<LeaveRequestDto>> CreateLeaveRequest([FromBody] CreateLeaveRequestDto dto)
        {
            var createValidation = await _createLeaveRequestDtoValidator.ValidateAsync(dto);
            if (!createValidation.IsValid)
                return BadRequest(new { errors = createValidation.Errors.Select(e => e.ErrorMessage) });

            try
            {
                var employeeId = GetCurrentUserId();
                var result = await _leaveService.CreateAsync(employeeId, dto);
                return Ok(result);
                //return CreatedAtAction(nameof(GetMyLeaves), new { id = result.Id }, result);

            }
            catch (InvalidOperationException ex)
            {

                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("mine")]
        [Authorize(Roles = "Employee,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<LeaveRequestDto>>> GetMyLeaves()
        {
            var empolyeeId = GetCurrentUserId();
            var result = await _leaveService.GetEmployeeLeaveAsync(empolyeeId);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(Roles = "Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<LeaveRequestDto>> GetAllLeaves(
            [FromQuery] LeaveStatus? status = null,
            [FromQuery] int? employeeId = null)
        {
            var result = await _leaveService.GetAllAsync(status, employeeId);
            return Ok(result);
        }

        [HttpPut("{id}/approve")]
        [Authorize(Roles = "Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<LeaveRequestDto>> ApproveLeave(int id)
        {
            try
            {
                var result = await _leaveService.ApproveAsync(id);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {

                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}/reject")]
        [Authorize(Roles = "Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<LeaveRequestDto>> RejectLeave(int id)
        {
            try
            {
                var result = await _leaveService.RejectAsync(id);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {

                return BadRequest(new { message = ex.Message });

            }
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            return int.Parse(userIdClaim ?? "0");
        }
    }
}
