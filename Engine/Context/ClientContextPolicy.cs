using Microsoft.Extensions.ObjectPool;

namespace GenHTTP.Engine.Context;

public class ClientContextPolicy : PooledObjectPolicy<ClientContext>
{

    public override ClientContext Create() => new(new());

    public override bool Return(ClientContext obj)
    {
        return true;
    }

}
