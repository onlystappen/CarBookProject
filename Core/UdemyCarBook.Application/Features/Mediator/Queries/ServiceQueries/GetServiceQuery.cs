using MediatR;
using UdemyCarBook.Application.Features.Mediator.Results.ServiceResults;
using System.Collections.Generic;

namespace UdemyCarBook.Application.Features.Mediator.Queries.ServiceQueries
{
    public class GetServiceQuery : IRequest<List<GetServiceQueryResult>>
    {
    }
}
