namespace Consumer.Features.Counter.Slices.Increment;

using Consumer.Plugins.Journal.Contracts.Requests;

public sealed record IncrementRequest(int Amount) : Journaled<IncrementResponse> {
    public static HttpMethod Method => HttpMethod.Post;
    public static string Route => "/api/counter/increment";
}
