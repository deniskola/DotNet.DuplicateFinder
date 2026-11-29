using DuplicateFinder.Matchers;

namespace DuplicateFinder.Builders
{
    /// <summary>
    /// Builds duplicate detection configurations for a collection.
    /// </summary>
    /// <typeparam name="T">The collection element type.</typeparam>
    public sealed class DuplicateFinderBuilder<T>
    {
        private readonly IEnumerable<T> _source;

        /// <summary>
        /// Initializes a new builder with the source collection.
        /// </summary>
        /// <param name="source">The collection to search.</param>
        public DuplicateFinderBuilder(IEnumerable<T> source)
        {
            ArgumentNullException.ThrowIfNull(source);
            _source = source;
        }

        /// <summary>
        /// Specifies the value used to identify duplicates.
        /// </summary>
        /// <typeparam name="TKey">The key type.</typeparam>
        /// <param name="selector">The function used to select the comparison key.</param>
        /// <param name="comparer">The optional equality comparer.</param>
        /// <returns>A matcher for finding duplicates.</returns>
        public DuplicateFinderMatcher<T, TKey> MatchBy<TKey>(
            Func<T,TKey> selector,
            IEqualityComparer<TKey>? comparer = null)
        {
            ArgumentNullException.ThrowIfNull(selector);

            return new DuplicateFinderMatcher<T, TKey>(
                _source,
                selector,
                comparer);
        }
    }
}
