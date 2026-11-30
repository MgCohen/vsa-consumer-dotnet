namespace Terminal.Features.Counter.Slices.Increment;

using Umpire.Vsa.Contracts.Requests;

public sealed record IncrementRequest(int Times = 3) : IRequest<IncrementResponse>;
