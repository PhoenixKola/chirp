namespace Api.Contracts;

public record UserResponse(Guid Id, string Username, string DisplayName, string? Bio, DateTimeOffset CreatedAt);
public record PostResponse(Guid Id, string Content, DateTimeOffset CreatedAt, Guid UserId, string Username, string DisplayName, int LikeCount, int CommentCount);