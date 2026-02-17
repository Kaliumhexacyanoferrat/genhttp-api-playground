namespace GenHTTP.Api.Draft.Protocol;

public interface IRequestBody
{

    /// <summary>
    /// Provides the body of the request as a stream.
    /// </summary>
    /// <param name="enableBuffering">If enabled, the server will cache the data, allowing the stream to be seeked</param>
    /// <returns>The stream created to access the body</returns>
    Stream AsStream(bool enableBuffering);

    /// <summary>
    /// Reads the whole request body into a byte array.
    /// </summary>
    /// <returns>The byte array read from the request body</returns>
    byte[] AsBuffer();

}
