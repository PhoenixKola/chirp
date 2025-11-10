namespace Api.Contracts;

public record CreateUserRequest(string Username, string DisplayName, string? Bio);
public record CreatePostRequest(Guid UserId, string Content);