using DataLayer;
using DataLayer.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class BusinessCar : IBusinessCar
    {
        private readonly ICarRepository carRepository;

        public BusinessCar(ICarRepository carRepository)
        {
            this.carRepository = carRepository;
        }
        public string DeleteCar(Car car)
        {
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(car, null, null);

            if (!Validator.TryValidateObject(car, validationContext, validationResults, true))
            {
                return string.Join(", ", validationResults.Select(vr => vr.ErrorMessage));
            }

            if (carRepository.DeleteCar(car))
            {
                return "Uspešno obrisan!";
            }

            return "Greška pri brisanju!";
        }

        public List<Car> SortPrices()
        {
            return carRepository.GetCars()
                .OrderByDescending(item => item.Price)
                .ToList();
        }

        /* public List<Car> SortPrices()
        {
            var x = from item in carRepository.GetCars()
                    orderby item.Price descending select item;
            retrun x.ToList();
        } */
    }
}
