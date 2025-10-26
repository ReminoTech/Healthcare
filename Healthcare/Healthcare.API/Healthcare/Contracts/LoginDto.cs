namespace Healthcare.Api.Contracts;

public sealed record LoginDto(
    string Username,
    string? Password,
    string[]? Roles // optional; defaults applied in controller
);
