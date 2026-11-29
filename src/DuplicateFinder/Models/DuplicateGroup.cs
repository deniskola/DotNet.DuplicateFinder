
namespace DuplicateFinder.Models
{
    /// <summary>
    /// Represents a group of objects with the same comparison key.
    /// </summary>
    /// <typeparam name="T">The object type.</typeparam>
    /// <typeparam name="TKey">The comparison key type.</typeparam>
    public sealed class DuplicateGroup<T, TKey>
    {
        /// <summary>
        /// Gets the key shared by the duplicate objects.
        /// </summary>
        public TKey Key { get; }

        /// <summary>
        /// Gets the objects in the duplicate group.
        /// </summary>
        public IReadOnlyList<T> Items { get; }

        /// <summary>
        /// Gets the number of objects in the group.
        /// </summary>
        public int Count => Items.Count;

        /// <summary>
        /// Initializes a new duplicate group.
        /// </summary>
        /// <param name="key">The shared comparison key.</param>
        /// <param name="items">The objects belonging to the group.</param>

        public DuplicateGroup(TKey key, IEnumerable<T> items)
        {
            ArgumentNullException.ThrowIfNull(items);

            Key = key;
            Items = items.ToArray();
        }
    }
}
