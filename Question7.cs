/// Dependency Injection (DI) in ASP.NET Core is used to manage object creation and dependencies automatically.
/// Services are registered in Program.cs using methods like:

builder.Services.AddScoped<IMyService, MyService>();

///  Then injected into controllers via constructor:

public class MyController
{
    private readonly IMyService _service;

    public MyController(IMyService service)
    {
        _service = service;
    }
}

/// This improves loose coupling, testability, and maintainability.