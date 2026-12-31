using System.Globalization;
using UniManage.Shared.Infrastructure.Utilities;

namespace UniManage.Shared.Application.Modules.System.SyNumberingRule;

/// <summary>
/// Shared helper utilities for numbering rule processing.
/// </summary>
public static class NumberingRuleHelper
{
    /// <summary>
    /// Supported sequence reset policy values.
    /// </summary>
    public static readonly HashSet<string> ValidResetPolicies = new(StringComparer.OrdinalIgnoreCase)
    {
        "none",
        "yearly",
        "monthly",
        "daily"
    };

    /// <summary>
    /// Builds a preview sample code based on the rule configuration and next sequence value.
    /// Format: {Prefix}{Separator}{DateFormatted?}{Separator?}{(CurrentValue + 1).PadLeft(SequenceLength, '0')}
    /// </summary>
    public static string BuildSampleCode(
        string prefix,
        string? dateFormat,
        string separator,
        int sequenceLength,
        long currentValue)
    {
        var sep = separator ?? string.Empty;
        var parts = new List<string>(3);

        if (!string.IsNullOrWhiteSpace(prefix))
        {
            parts.Add(prefix.Trim());
        }

        if (!string.IsNullOrWhiteSpace(dateFormat))
        {
            parts.Add(DateTimeHelper.Now.ToString(dateFormat.Trim(), CultureInfo.InvariantCulture));
        }

        var nextValue = currentValue < 0 ? 1 : currentValue + 1;
        var padLength = sequenceLength < 1 ? 1 : sequenceLength;
        parts.Add(nextValue.ToString(CultureInfo.InvariantCulture).PadLeft(padLength, '0'));

        return string.Join(sep, parts);
    }

    /// <summary>
    /// Checks whether the given date format string is valid for <see cref="DateTime.ToString(string)"/>.
    /// </summary>
    public static bool IsValidDateFormat(string? dateFormat)
    {
        if (string.IsNullOrWhiteSpace(dateFormat))
        {
            return true;
        }

        try
        {
            _ = DateTimeHelper.Now.ToString(dateFormat.Trim(), CultureInfo.InvariantCulture);
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
