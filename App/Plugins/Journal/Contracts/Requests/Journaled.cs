namespace Consumer.Plugins.Journal.Contracts.Requests;

using Umpire.Vsa.Contracts.Requests;

public abstract record Journaled<TResponse> : IRequest<TResponse> where TResponse : IResponse;
