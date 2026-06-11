using MediatR;

namespace SchoolApi.Application.Abstractions.Messaging;

public interface ICommand<out TResponse> : IRequest<TResponse>;
