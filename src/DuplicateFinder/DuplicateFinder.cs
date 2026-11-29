using DuplicateFinder.Builders;

namespace DuplicateFinder
{
    /// <summary>
    /// Provides methods for finding duplicate objects in collections.
    /// </summary>
    public static class DuplicateFinder
    {
        /// <summary>
        /// Creates a builder for the specified collection.
        /// </summary>
        /// <typeparam name="T">The collection element type.</typeparam>
        /// <param name="source">The collection to search.</param>
        /// <returns>A builder for configuring duplicate detection.</returns>
        public static DuplicateFinderBuilder<T> For<T>(
            IEnumerable<T> source)
        {
            return new DuplicateFinderBuilder<T>(source);
        }
    }
}