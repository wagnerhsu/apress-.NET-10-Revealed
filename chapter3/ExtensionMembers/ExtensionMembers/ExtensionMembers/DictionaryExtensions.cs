namespace ExtensionMembers;

public static class DictionaryExtensions
{
    extension<TKey, TValue>(IDictionary<TKey, TValue> dict)
    {
        public TValue this[TKey key, TValue defaultValue] =>
        dict.TryGetValue(key, out var value) ? value : defaultValue;
    }
}