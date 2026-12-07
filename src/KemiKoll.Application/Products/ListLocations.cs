namespace KemiKoll.Application.Products;

/// <summary>
/// Use case: the locations already used in the inventory, for the suggestions under the
/// Location field, so the same place is typed the same way ("Paint room", not also "paint room ").
/// </summary>
/// <param name="products">Where products are stored.</param>
public sealed class ListLocations(IProductRepository products)
{
    /// <summary>Returns each location once, sorted A–Z.</summary>
    /// <remarks>
    /// Spellings that differ only in upper/lower case count as one location; the spelling
    /// used by most products is returned (on a tie, the first in A–Z order).
    /// </remarks>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The locations, without blanks.</returns>
    public async Task<IReadOnlyList<string>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var all = await products.ListAsync(cancellationToken).ConfigureAwait(false);

        return all
            .Select(product => product.Location)
            .OfType<string>()
            .GroupBy(location => location, StringComparer.OrdinalIgnoreCase)
            .Select(group => group
                .GroupBy(spelling => spelling, StringComparer.Ordinal)
                .OrderByDescending(spelling => spelling.Count())
                .ThenBy(spelling => spelling.Key, StringComparer.Ordinal)
                .First().Key)
            .Order(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
