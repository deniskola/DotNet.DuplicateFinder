using DuplicateFinder.Matchers;

namespace DuplicateFinder.Builders
{
    public sealed class DuplicateFinderBuilder<T>
    {
        private readonly IEnumerable<T> _source;

        public DuplicateFinderBuilder(IEnumerable<T> source)
        {
            ArgumentNullException.ThrowIfNull(source);
            _source = source;
        }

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
