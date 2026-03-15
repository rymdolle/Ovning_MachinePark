namespace MachinePark.Client.Dto;

public record LoginRequest(string Username, string Password, string? ReturnUrl = null);
