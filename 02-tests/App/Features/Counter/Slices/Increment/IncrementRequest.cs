namespace Tested.Features.Counter.Slices.Increment;

using Umpire.Vsa.Contracts.Requests;

public sealed record IncrementRequest : IRequest<IncrementResponse>;
