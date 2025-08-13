using DataLayer.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public interface IBusinessCar
    {
        string DeleteCar (Car car);
        List<Car> SortPrices ();
    }
}
