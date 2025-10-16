using System;
using System.Collections;
using System.Collections.Generic;

namespace MyLibrary
{
    public class CarCatalog : IEnumerable<Car>
    {
        private readonly Car[] cars;
        public CarCatalog(Car[] cars) => this.cars = cars ?? Array.Empty<Car>();

        public IEnumerator<Car> GetEnumerator()
        {
            for (int i = 0; i < cars.Length; i++)
                yield return cars[i];
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public IEnumerable<Car> Reverse()
        {
            for (int i = cars.Length - 1; i >= 0; i--)
                yield return cars[i];
        }

        public IEnumerable<Car> FilterByYear(int minYear)
        {
            foreach (var c in cars)
                if (c.Year >= minYear)
                    yield return c;
        }

        public IEnumerable<Car> FilterBySpeed(int minSpeed)
        {
            foreach (var c in cars)
                if (c.MaxSpeed >= minSpeed)
                    yield return c;
        }
    }
}
