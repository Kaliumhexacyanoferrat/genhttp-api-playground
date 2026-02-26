using GenHTTP.Engine.Draft.Types;

namespace GenHTTP.Engine.Draft.Context;

public record ClientContext(Request Request)
{

    public void Reset() => Request.Reset();

}
