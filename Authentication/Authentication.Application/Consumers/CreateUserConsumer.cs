using Authentication.Application.Auth;
using Framework.Contracts.Users;
using MassTransit;

namespace Authentication.Application.Consumers;

public class CreateUserConsumer(IMediator mediator) : IConsumer<CreateUserEvent>
{
    public async Task Consume(ConsumeContext<CreateUserEvent> context)
    {
        var request = new CreateUserRequest
        {
            Id = context.Message.userId,
            UserName = context.Message.userName,
            Password = context.Message.password,
            Role = context.Message.roles,
            DisplayName = context.Message.displayName
        };
        var result = await mediator.Send(request);
        result.ThrowIfFailed();
    }
}