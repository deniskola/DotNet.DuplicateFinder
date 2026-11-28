using DuplicateFinder.Builders;

namespace DuplicateFinder
{
    public static class DuplicateFinder
    {
        public static DuplicateFinderBuilder<T> For<T>(
            IEnumerable<T> source)
        {
            return new DuplicateFinderBuilder<T>(source);
        }
    }
}