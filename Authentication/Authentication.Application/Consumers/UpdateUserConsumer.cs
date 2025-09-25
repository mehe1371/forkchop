using Authentication.Application.Auth;
using Framework.Contracts.Users;
using MassTransit;

namespace Authentication.Application.Consumers;

public class UpdateUserConsumer(IMediator mediator) : IConsumer<UpdateUserEvent>
{
    public async Task Consume(ConsumeContext<UpdateUserEvent> context)
    {
        var request = new UpdateUserRequest
        {
            Id = context.Message.userId,
            DisplayName = context.Message.displayName,
            Roles = context.Message.roles
        };
        var result = await mediator.Send(request);
        result.ThrowIfFailed();
    }
}