namespace GenHTTP.Api.Draft.Draft.Content;

public interface IHandlerBuilder : IBuilder<IHandler>;

public interface IHandlerBuilder<out TBuilder> : IHandlerBuilder;
