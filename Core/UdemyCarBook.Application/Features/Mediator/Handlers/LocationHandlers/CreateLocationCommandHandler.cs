using MediatR;
using UdemyCarBook.Application.Interfaces;
using UdemyCarBook.Application.Features.Mediator.Commands.LocationCommands;
using Microsoft.CodeAnalysis;
using UdemyCarBook.Domain.Entities;

namespace UdemyCarBook.Application.Locations.Mediator.Handlers.LocationHandlers
{
    public class CreateLocationCommandHandler : IRequestHandler<CreateLocationCommand>
    {
        private readonly IRepository<Locaiton> _repository;
        public CreateLocationCommandHandler(IRepository<Locaiton> repository)
        {
            _repository = repository;
        }
        public async Task Handle(CreateLocationCommand request, CancellationToken cancellationToken)
        {

            await _repository.CreateAsync(new Locaiton
            {
                Name = request.Name,
                



            });
        }
    }
}
