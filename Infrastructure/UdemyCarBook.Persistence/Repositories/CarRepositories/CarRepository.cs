using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UdemyCarBook.Application.Interfaces.CarInterfaces;
using UdemyCarBook.Domain.Entities;
using UdemyCarBook.Persistence.Context;

namespace UdemyCarBook.Persistence.Repositories.CarRepository
{
    public class CarRepository : ICarRepository
    {
        private readonly CarbookContext _context;
        public CarRepository(CarbookContext context )
        {
            _context = context;
        }

        public List<Car> GetCarListWithBrands()
        {
            var values = _context.Set<Car>().Include(x => x.Brand).ToList();
            return values;
        }
    }
}
