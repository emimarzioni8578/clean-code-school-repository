namespace SchoolApi.Application.Common;

public sealed record ServiceError(ServiceErrorType Type, string Message);
