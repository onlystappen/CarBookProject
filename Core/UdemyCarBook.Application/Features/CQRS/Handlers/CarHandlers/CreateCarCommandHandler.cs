using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBook.Application.Interfaces;
using UdemyCarBook.Domain.Entities;

namespace UdemyCarBook.Application.Features.CQRS.Handlers.CarHandlers
{
    public class CreateCarCommandHandler
    {
        private readonly IRepository<Car> _repository;
        public CreateCarCommandHandler(IRepository<Car> repository)
        {
            _repository = repository;
        }

        public async Task Handle(Commands.CarCommands.CreateCarCommand command)
        {
            await _repository.CreateAsync(new Car
            {
               BrandID = command.BrandID,
               CarID = command.CarID,
               Transmission = command.Transmission,
               Seat = command.Seat,
               Model = command.Model,
               Luggage = command.Luggage,
               BigImageUrl = command.BigImageUrl,
               CoverImageUrl=command.CoverImageUrl,
               Fuel = command.Fuel,
               Km = command.Km
            });
        }
    }
}
