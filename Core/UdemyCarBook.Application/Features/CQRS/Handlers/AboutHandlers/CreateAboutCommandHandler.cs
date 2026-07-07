using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBook.Application.Interfaces; // IRepository<T> için doğru using eklenmeli
using UdemyCarBook.Domain.Entities; // About için doğru using eklenmeli
using UdemyCarBook.Application.Features.CQRS.Commands; // CreateAboutCommand için doğru using eklenmeli

namespace UdemyCarBook.Application.Features.CQRS.Handlers.AboutHandlers
{
    public class CreateAboutCommandHandler
    {
        private readonly IRepository<About> _repository;

        public CreateAboutCommandHandler(IRepository<About> repository)
        {
            _repository = repository;
        }

        public async Task Handle(Commands.AboutCommands.CreateAboutCommand command)
        {
            await _repository.CreateAsync(new About
            {
                Title = command.Title,
                Description = command.Description,
                ImageUrl = command.ImageUrl,


            });
        }
    }
}
