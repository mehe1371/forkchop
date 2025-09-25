using Authentication.Application.Auth;
using Framework.Contracts.Users;
using MassTransit;

namespace Authentication.Application.Consumers;

public class ActivateUserConsumer(IMediator mediator) : IConsumer<ActivateUserEvent>
{
    public async Task Consume(ConsumeContext<ActivateUserEvent> context)
    {
        var request = new ActivateUserRequest
        {
            UserId = context.Message.userId
        };
        var result = await mediator.Send(request);
        result.ThrowIfFailed();
    }
}