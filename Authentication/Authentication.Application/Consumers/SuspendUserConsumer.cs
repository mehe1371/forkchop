using Authentication.Application.Auth;
using Framework.Contracts.Users;
using MassTransit;

namespace Authentication.Application.Consumers;

public class SuspendUserConsumer(IMediator mediator) : IConsumer<SuspendUserEvent>
{
    public async Task Consume(ConsumeContext<SuspendUserEvent> context)
    {
        var request = new SuspendUserRequest
        {
            UserId = context.Message.userId
        };
        var result = await mediator.Send(request);
        result.ThrowIfFailed();
    }
}