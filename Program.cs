using WebApiCopilot.Models;
using WebApiCopilot.Services;
using WebApiCopilot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<UserStore>();
builder.Services.AddSingleton<ValidationService>();
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.OAuthAppName("WebApiCopilot");
        options.OAuthUsePkce();
    });
}

app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseMiddleware<TokenValidationMiddleware>();

app.UseMiddleware<RequestLoggingMiddleware>();

app.UseHttpsRedirection();

app.MapGet("/users", (UserStore store) => Results.Ok(store.GetAll()))
    .WithName("GetUsers");

app.MapGet("/users/{id}", (Guid id, UserStore store) =>
{
    var user = store.GetById(id);
    return user is not null ? Results.Ok(user) : Results.NotFound();
})
    .WithName("GetUserById");

app.MapPost("/users", (CreateUserRequest request, UserStore store, ValidationService validator) =>
{
    var emailValidation = validator.ValidateEmail(request.Email);
    if (!emailValidation.IsValid)
        return Results.BadRequest(new { error = emailValidation.Message });

    var firstNameValidation = validator.ValidateFirstName(request.FirstName);
    if (!firstNameValidation.IsValid)
        return Results.BadRequest(new { error = firstNameValidation.Message });

    var lastNameValidation = validator.ValidateLastName(request.LastName);
    if (!lastNameValidation.IsValid)
        return Results.BadRequest(new { error = lastNameValidation.Message });

    var roleValidation = validator.ValidateRole(request.Role);
    if (!roleValidation.IsValid)
        return Results.BadRequest(new { error = roleValidation.Message });

    var user = new User
    {
        Id = Guid.NewGuid(),
        FirstName = request.FirstName,
        LastName = request.LastName,
        Email = request.Email,
        Role = request.Role,
        CreatedAt = DateTime.UtcNow,
    };

    store.Add(user);
    return Results.Created($"/users/{user.Id}", user);
})
    .WithName("CreateUser");

app.MapPut("/users/{id}", (Guid id, UpdateUserRequest request, UserStore store, ValidationService validator) =>
{
    if (!string.IsNullOrWhiteSpace(request.Email))
    {
        var emailValidation = validator.ValidateEmail(request.Email);
        if (!emailValidation.IsValid)
            return Results.BadRequest(new { error = emailValidation.Message });
    }

    if (!string.IsNullOrWhiteSpace(request.FirstName))
    {
        var firstNameValidation = validator.ValidateFirstName(request.FirstName);
        if (!firstNameValidation.IsValid)
            return Results.BadRequest(new { error = firstNameValidation.Message });
    }

    if (!string.IsNullOrWhiteSpace(request.LastName))
    {
        var lastNameValidation = validator.ValidateLastName(request.LastName);
        if (!lastNameValidation.IsValid)
            return Results.BadRequest(new { error = lastNameValidation.Message });
    }

    if (!string.IsNullOrWhiteSpace(request.Role))
    {
        var roleValidation = validator.ValidateRole(request.Role);
        if (!roleValidation.IsValid)
            return Results.BadRequest(new { error = roleValidation.Message });
    }

    var updatedUser = store.Update(id, request);
    return updatedUser is not null ? Results.Ok(updatedUser) : Results.NotFound();
})
    .WithName("UpdateUser");

app.MapDelete("/users/{id}", (Guid id, UserStore store) =>
{
    return store.Delete(id) ? Results.NoContent() : Results.NotFound();
})
    .WithName("DeleteUser");

app.Run();
