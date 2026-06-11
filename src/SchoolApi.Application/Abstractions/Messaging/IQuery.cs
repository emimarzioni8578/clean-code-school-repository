using MediatR;

namespace SchoolApi.Application.Abstractions.Messaging;

public interface IQuery<out TResponse> : IRequest<TResponse>;
