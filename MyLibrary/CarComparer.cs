using System;
using System.Collections.Generic;

namespace MyLibrary
{
    public enum SortBy { Name, Year, Speed }

    public class CarComparer : IComparer<Car>
    {
        private readonly SortBy sortBy; private readonly bool desc;
        public CarComparer(SortBy sortBy, bool desc = false) { this.sortBy = sortBy; this.desc = desc; }

        public int Compare(Car? x, Car? y)
        {
            if (x == null || y == null) throw new ArgumentNullException();
            int cmp = sortBy switch
            {
                SortBy.Name => string.Compare(x.Name, y.Name, StringComparison.OrdinalIgnoreCase),
                SortBy.Year => x.Year.CompareTo(y.Year),
                SortBy.Speed => x.MaxSpeed.CompareTo(y.MaxSpeed),
                _ => 0
            };
            return desc ? -cmp : cmp;
        }
    }
}
