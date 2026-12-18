namespace NileWings.Application.Data;

/// <summary>
/// Materializers over an in-memory sequence, so the services read the same whether the store is
/// memory-backed or SQL-backed. A SQL implementation of <c>INileWingsStore</c> exposes
/// <c>DbSet&lt;T&gt;</c> sets, and EF Core's own <c>*Async</c> extensions then take precedence over these.
/// </summary>
public static class MemoryQueryExtensions
{
    public static Task<List<T>> ToListAsync<T>(this IEnumerable<T> source, CancellationToken ct = default) =>
        Task.FromResult(source.ToList());

    public static Task<T?> FirstOrDefaultAsync<T>(this IEnumerable<T> source, CancellationToken ct = default) =>
        Task.FromResult(source.FirstOrDefault());

    public static Task<T?> FirstOrDefaultAsync<T>(this IEnumerable<T> source, Func<T, bool> predicate, CancellationToken ct = default) =>
        Task.FromResult(source.FirstOrDefault(predicate));

    public static Task<T> FirstAsync<T>(this IEnumerable<T> source, CancellationToken ct = default) =>
        Task.FromResult(source.First());

    public static Task<T> FirstAsync<T>(this IEnumerable<T> source, Func<T, bool> predicate, CancellationToken ct = default) =>
        Task.FromResult(source.First(predicate));

    public static Task<bool> AnyAsync<T>(this IEnumerable<T> source, CancellationToken ct = default) =>
        Task.FromResult(source.Any());

    public static Task<bool> AnyAsync<T>(this IEnumerable<T> source, Func<T, bool> predicate, CancellationToken ct = default) =>
        Task.FromResult(source.Any(predicate));

    public static Task<int> CountAsync<T>(this IEnumerable<T> source, CancellationToken ct = default) =>
        Task.FromResult(source.Count());

    public static Task<int> CountAsync<T>(this IEnumerable<T> source, Func<T, bool> predicate, CancellationToken ct = default) =>
        Task.FromResult(source.Count(predicate));

    public static Task<int> SumAsync<T>(this IEnumerable<T> source, Func<T, int> selector, CancellationToken ct = default) =>
        Task.FromResult(source.Sum(selector));

    public static Task<int?> SumAsync<T>(this IEnumerable<T> source, Func<T, int?> selector, CancellationToken ct = default) =>
        Task.FromResult(source.Sum(selector));

    public static Task<decimal> SumAsync<T>(this IEnumerable<T> source, Func<T, decimal> selector, CancellationToken ct = default) =>
        Task.FromResult(source.Sum(selector));

    public static Task<decimal?> SumAsync<T>(this IEnumerable<T> source, Func<T, decimal?> selector, CancellationToken ct = default) =>
        Task.FromResult(source.Sum(selector));

    public static Task<Dictionary<TKey, TSource>> ToDictionaryAsync<TSource, TKey>(
        this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, CancellationToken ct = default)
        where TKey : notnull =>
        Task.FromResult(source.ToDictionary(keySelector));

    public static Task<Dictionary<TKey, TValue>> ToDictionaryAsync<TSource, TKey, TValue>(
        this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> valueSelector,
        CancellationToken ct = default)
        where TKey : notnull =>
        Task.FromResult(source.ToDictionary(keySelector, valueSelector));
}
