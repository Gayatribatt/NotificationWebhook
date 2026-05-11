namespace NotificationWebhookSystem.Dto;

public record PagedResponse<T>(IReadOnlyCollection<T> Items, int Page, int PageSize, int TotalCount);
