using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Tavstal.PayPalSDK.Models.Common;
using Tavstal.PayPalSDK.Serialization;

namespace Tavstal.PayPalSDK.Http;

/// <summary>
/// Represents the base class for HTTP requests in the PayPal SDK.
/// </summary>
public abstract class HttpRequestBase
{
    /// <summary>
    /// Gets the HTTP method for the request (e.g., GET, POST).
    /// </summary>
    public HttpMethod Method { get; }

    /// <summary>
    /// Gets or sets the request URI.
    /// </summary>
    public Uri RequestUri { get; protected set; }

    /// <summary>
    /// Gets the collection of HTTP headers for the request.
    /// </summary>
    public Dictionary<string, string> Headers { get; protected set; } = [];

    /// <summary>
    /// Gets or sets the HTTP content sent with the request.
    /// </summary>
    public HttpContent? Content { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="HttpRequestBase"/> class.
    /// </summary>
    /// <param name="method">The HTTP method to be used for the request (e.g., GET, POST).</param>
    /// <param name="url">The URL to which the request will be sent.</param>
    protected HttpRequestBase(HttpMethod method, string url)
    {
        Method = method;
        RequestUri = new Uri(url, UriKind.Relative);
    }

    /// <summary>
    /// Asynchronously deserializes an error response from an HTTP response message.
    /// </summary>
    /// <param name="response">
    /// The <see cref="HttpResponseMessage"/> from which the error response will be extracted and deserialized.
    /// The response content should contain a JSON representation of an error response.
    /// </param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> that can be used to cancel the asynchronous operation.</param>
    /// <returns>
    /// A <see cref="Task"/> that represents the asynchronous operation. The task result contains
    /// the deserialized <see cref="ErrorResponse"/> object, or <c>null</c> if the response content
    /// is empty or cannot be deserialized.
    /// </returns>
    /// <exception cref="System.Net.Http.HttpRequestException">
    /// Thrown when an error occurs during the HTTP content reading operation.
    /// </exception>
    public async Task<ErrorResponse?> GetErrorResponseAsync(HttpResponseMessage response,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync(PayPalSDKJsonContext.Default.ErrorResponse,
                cancellationToken: cancellationToken);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>
    /// Converts the current request to a <see cref="HttpRequestMessage"/>.
    /// </summary>
    /// <returns>An <see cref="HttpRequestMessage"/> representing the current request.</returns>
    public HttpRequestMessage ToHttpRequestMessage()
    {
        var requestMessage = new HttpRequestMessage();
        requestMessage.Method = Method;
        requestMessage.RequestUri = RequestUri;
        requestMessage.Content = Content;
        foreach (var header in Headers)
            requestMessage.Headers.TryAddWithoutValidation(header.Key, header.Value);
        return requestMessage;
    }
}

/// <summary>
/// Represents a generic base class for HTTP requests in the PayPal SDK.
/// </summary>
/// <typeparam name="T">The type of the expected response.</typeparam>
public abstract class HttpRequestBase<T> : HttpRequestBase where T : class
{
    /// <summary>
    /// Initializes a new instance of the <see cref="HttpRequestBase{T}"/> class.
    /// </summary>
    /// <param name="method">The HTTP method to be used for the request (e.g., GET, POST).</param>
    /// <param name="url">The URL to which the request will be sent.</param>
    protected HttpRequestBase(HttpMethod method, string url)
        : base(method, url)
    {
    }

    /// <summary>
    /// Asynchronously reads and deserializes the response body into <typeparamref name="T"/> using
    /// the SDK's source-generated <see cref="PayPalSDKJsonContext"/>.
    /// </summary>
    /// <param name="response">The HTTP response message whose content will be deserialized.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
    /// <returns>
    /// A task that resolves to the deserialized instance of <typeparamref name="T"/>,
    /// or <c>null</c> if the content is empty.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when <typeparamref name="T"/> is not registered in <see cref="PayPalSDKJsonContext"/>.
    /// </exception>
    public async Task<T?> GetResponseBodyAsync(HttpResponseMessage response,
        CancellationToken cancellationToken = default)
    {
        var typeInfo = (JsonTypeInfo<T>?)PayPalSDKJsonContext.Default.GetTypeInfo(typeof(T));
        if (typeInfo == null)
            throw new InvalidOperationException(
                $"Type {typeof(T).Name} is not registered in the provided JsonSerializerContext.");
        return await response.Content.ReadFromJsonAsync(typeInfo, cancellationToken: cancellationToken);
    }


    /// <summary>
    /// Asynchronously reads and deserializes the response body into <typeparamref name="T"/> using
    /// a caller-supplied <see cref="JsonTypeInfo{T}"/>.
    /// </summary>
    /// <param name="response">The HTTP response message whose content will be deserialized.</param>
    /// <param name="jsonTypeInfo">
    /// The <see cref="JsonTypeInfo{T}"/> that controls deserialization. Use this overload when
    /// you need to supply a type info from a context other than <see cref="PayPalSDKJsonContext"/>.
    /// </param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
    /// <returns>
    /// A task that resolves to the deserialized instance of <typeparamref name="T"/>,
    /// or <c>null</c> if the content is empty.
    /// </returns>
    public async Task<T?> GetResponseBodyAsync(HttpResponseMessage response, JsonTypeInfo<T> jsonTypeInfo,
        CancellationToken cancellationToken = default) =>
        await response.Content.ReadFromJsonAsync(jsonTypeInfo, cancellationToken: cancellationToken);
}