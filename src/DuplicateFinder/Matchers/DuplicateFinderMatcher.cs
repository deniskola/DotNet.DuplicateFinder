using DuplicateFinder.Models;

namespace DuplicateFinder.Matchers
{
    public sealed class DuplicateFinderMatcher<T, TKey>
    {
        private readonly IEnumerable<T> _source;
        private readonly Func<T, TKey> _selector;
        private readonly IEqualityComparer<TKey>? _comparer;

        public DuplicateFinderMatcher(
            IEnumerable<T> source,
            Func<T, TKey> selector,
            IEqualityComparer<TKey>? comparer)
        {
            _source = source;
            _selector = selector;
            _comparer = comparer;
        }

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
