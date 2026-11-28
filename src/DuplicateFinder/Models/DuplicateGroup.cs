using System;
using System.Collections.Generic;
using System.Text;

namespace DuplicateFinder.Models
{
    
    public sealed class DuplicateGroup<T, TKey>
    {
        public TKey Key { get; } 

        public IReadOnlyList<T> Items { get; }

        public int Count => Items.Count;

        public DuplicateGroup(TKey key, IEnumerable<T> items)
        {
            ArgumentNullException.ThrowIfNull(items);

            Key = key;
            Items = items.ToArray();
        }
    }
}
