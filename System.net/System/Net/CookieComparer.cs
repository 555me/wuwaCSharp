namespace System.Net;

internal static class CookieComparer
{
	internal static bool Equals(Cookie left, Cookie right)
	{
		if (!string.Equals(left.Name, right.Name, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (!EqualDomains(left.Domain, right.Domain))
		{
			return false;
		}
		return string.Equals(left.Path, right.Path, StringComparison.Ordinal);
	}

	internal static bool EqualDomains(ReadOnlySpan<char> left, ReadOnlySpan<char> right)
	{
		if (left.StartsWith('.'))
		{
			left = left.Slice(1);
		}
		if (right.StartsWith('.'))
		{
			right = right.Slice(1);
		}
		return left.Equals(right, StringComparison.OrdinalIgnoreCase);
	}
}
