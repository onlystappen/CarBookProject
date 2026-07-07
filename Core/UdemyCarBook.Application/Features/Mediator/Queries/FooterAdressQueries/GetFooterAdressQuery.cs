using MediatR;
using UdemyCarBook.Application.Features.Mediator.Results.FooterAdressResults;

namespace UdemyCarBook.Application.FooterAdresss.Mediator.Handlers.FooterAdressHandlers
{
    public class GetFooterAdressQuery: IRequest<List<GetFooterAdressQueryResult>>
    {
    }
}