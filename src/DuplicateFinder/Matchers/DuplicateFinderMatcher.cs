using DuplicateFinder.Models;

namespace DuplicateFinder.Matchers
{
    /// <summary>
    /// Finds duplicate objects based on a selected key.
    /// </summary>
    /// <typeparam name="T">The object type.</typeparam>
    /// <typeparam name="TKey">The comparison key type.</typeparam>
    public sealed class DuplicateFinderMatcher<T, TKey>
    {
        private readonly IEnumerable<T> _source;
        private readonly Func<T, TKey> _selector;
        private readonly IEqualityComparer<TKey>? _comparer;

        /// <summary>
        /// Initializes a new matcher with the specified collection and comparison settings.
        /// </summary>
        /// <param name="source">The collection to search.</param>
        /// <param name="selector">The function used to select the comparison key.</param>
        /// <param name="comparer">The optional equality comparer.</param>
        public DuplicateFinderMatcher(
            IEnumerable<T> source,
            Func<T, TKey> selector,
            IEqualityComparer<TKey>? comparer)
        {
            _source = source;
            _selector = selector;
            _comparer = comparer;
        }

        /// <summary>
        /// Finds and returns groups of duplicate objects.
        /// </summary>
        /// <returns>A collection of duplicate groups.</returns>
        public IReadOnlyList<DuplicateGroup<T, TKey>> Find()
        {
            return _source
                .GroupBy(_selector, _comparer)
                .Where(group => group.Skip(1).Any())
                .Select(group => new DuplicateGroup<T, TKey>(
                    group.Key,
                    group))
                .ToArray();
        }
    }
}
