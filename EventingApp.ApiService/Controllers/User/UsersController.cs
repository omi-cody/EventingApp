using System.ComponentModel;
using System.Security.Cryptography.Xml;
using EventingApp.ApiService.Controllers.User.Dto;
using EventingApp.ApiService.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventingApp.ApiService.Controllers.User;

public class UsersController(EventingDbContext dbContext):ApiControllerBase
{
   

    
    [HttpGet]
    [EndpointName("GetAllUsers")]
    [EndpointSummary("Get all users")]
    [EndpointDescription("Returns a list of all users.")]

    public async Task<IEnumerable<UserResponse>> GetAll([FromQuery] string? search) => await dbContext.Users.Where(x=>search == null || x.Name.ToLower().Contains(search.ToLower()))
        .OrderBy(x => x.Name)
        .Select(x=> new UserResponse(x.Id,x.Name,x.Email,x.Address))
        .ToArrayAsync();

    [HttpGet("{id:guid}")]
    [EndpointName("GetUserById")]
    [EndpointSummary("Get user by ID")]
    [EndpointDescription("Returns a single user by their unique identifier.")]
    public async Task<ActionResult<UserResponse>> Get([FromRoute,Description("The Id of the user to retireve")]Guid id)
    {
        var User = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == id);
        if (User == null)
        {
            return NotFound();
        }
        
        return Ok(UserResponse.From(User));
    }

    [HttpPost]
    [EndpointName("CreateUser")]
    [EndpointSummary("Create a new user")]
    [EndpointDescription("Creates a user and returns the location of the newly created resource.")]
    public  async Task<ActionResult> Create([FromBody, Description("The user details to create")]CreateUserRequestDto request)
    {
        var User = new Data.Entities.User
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email,
            Address = request.Address,
        };
        dbContext.Users.Add(User);
        await dbContext.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = User.Id }, User);
    }
    
    [HttpPut("{id:guid}")]
    [EndpointName("UpdateUser")]
    [EndpointSummary("Update user")]
    [EndpointDescription("Updates the details of an existing user.")]
    public async Task<IActionResult>Update(
        [FromRoute, Description("The ID of the user to update")]
        Guid id,
        [FromBody, Description("The updated user data")]
        UpdateUserRequestDto dto)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == id);
        if (user == null) return NotFound();

        user.Name = dto.Name;
        user.Email = dto.Email;
        user.Address = dto.Address;
        
        await dbContext.SaveChangesAsync();

        return NoContent();
    }
    
    [HttpDelete("{id:guid}")]
    [EndpointName("DeleteUser")]
    [EndpointSummary("Delete user")]
    [EndpointDescription("Removes a user by their unique identifier.")]
    public async Task<IActionResult> Delete([FromRoute, Description("The ID of the user to delete")] Guid id)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == id);
        if (user == null) return NotFound();



        dbContext.Users.Remove(user);
        await dbContext.SaveChangesAsync();
     

        return Ok();
    }
    
}