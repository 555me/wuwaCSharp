using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnrealEngine;

public static class ListExtensions
{
	public static bool TryPop<T>(this IList<T> list, [MaybeNullWhen(false)] out T result)
	{
		if (list.Count == 0)
		{
			result = default;
			return false;
		}
		result = list[list.Count - 1];
		list.RemoveAt(list.Count - 1);
		return true;
	}

	public static T Pop<T>(this IList<T> list)
	{
		if (list.Count == 0)
		{
			throw new ArgumentOutOfRangeException("list");
		}
		T result = list[list.Count - 1];
		list.RemoveAt(list.Count - 1);
		return result;
	}

	public static bool TryShift<T>(this IList<T> list, [MaybeNullWhen(false)] out T result)
	{
		if (list.Count == 0)
		{
			result = default;
			return false;
		}
		result = list[0];
		list.RemoveAt(0);
		return true;
	}

	public static T Shift<T>(this IList<T> list)
	{
		if (list.Count == 0)
		{
			throw new ArgumentOutOfRangeException("list");
		}
		T result = list[0];
		list.RemoveAt(0);
		return result;
	}

	public static void Swap<T>(this IList<T> list, int indexA, int indexB)
	{
		T value = list[indexA];
		list[indexA] = list[indexB];
		list[indexB] = value;
	}

	public static T? GetValueOrDefault<T>(this IReadOnlyList<T> list, int index)
	{
		if (index >= 0 && index < list.Count)
		{
			return list[index];
		}
		return default;
	}

	public static T GetValueOrDefault<T>(this IReadOnlyList<T> list, int index, T defaultValue)
	{
		if (index >= 0 && index < list.Count)
		{
			return list[index];
		}
		return defaultValue;
	}

	public static T? GetValueOrNull<T>(this IReadOnlyList<T> list, int index) where T : struct
	{
		if (index >= 0 && index < list.Count)
		{
			return list[index];
		}
		return null;
	}

	public static bool TryGetValue<T>(this IReadOnlyList<T> list, int index, [MaybeNullWhen(false)] out T value)
	{
		if (index >= 0 && index < list.Count)
		{
			value = list[index];
			return true;
		}
		value = default;
		return false;
	}

	public static T? FirstOrNull<T>(this IReadOnlyList<T> list) where T : struct
	{
		if (list.Count == 0)
		{
			return null;
		}
		return list[0];
	}

	public static T? FirstOrNull<T>(this IReadOnlyList<T> list, T? defaultValue) where T : struct
	{
		if (list.Count == 0)
		{
			return defaultValue;
		}
		return list[0];
	}

	public static T? FirstOrNull<T>(this IReadOnlyList<T> list, Func<T, bool> predicate) where T : struct
	{
		foreach (T item in list)
		{
			if (predicate(item))
			{
				return item;
			}
		}
		return null;
	}

	public static int IndexOf<T>(this IReadOnlyList<T> list, T obj)
	{
		ArgumentNullException.ThrowIfNull(list, "list");
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			if (EqualityComparer<T>.Default.Equals(list[i], obj))
			{
				return i;
			}
		}
		return -1;
	}

	public static int IndexOf<T>(this IReadOnlyList<T> list, Func<T, bool> predicate)
	{
		ArgumentNullException.ThrowIfNull(list, "list");
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			if (predicate(list[i]))
			{
				return i;
			}
		}
		return -1;
	}

	public static int ParseInt(this IReadOnlyList<string> list, int index, int defaultValue)
	{
		if (index >= 0 && index < list.Count && int.TryParse(list[index], out var result))
		{
			return result;
		}
		return defaultValue;
	}

	public static bool TryParseInt(this IReadOnlyList<string> list, int index, out int value)
	{
		if (index >= 0 && index < list.Count && int.TryParse(list[index], out value))
		{
			return true;
		}
		value = 0;
		return false;
	}

	public static int? ParseInt(this IReadOnlyList<string> list, int index)
	{
		if (index >= 0 && index < list.Count && int.TryParse(list[index], out var result))
		{
			return result;
		}
		return null;
	}

	public static float ParseFloat(this IReadOnlyList<string> list, int index, float defaultValue)
	{
		if (index >= 0 && index < list.Count && float.TryParse(list[index], out var result))
		{
			return result;
		}
		return defaultValue;
	}

	public static bool TryParseFloat(this IReadOnlyList<string> list, int index, out float value)
	{
		if (index >= 0 && index < list.Count && float.TryParse(list[index], out value))
		{
			return true;
		}
		value = 0f;
		return false;
	}

	public static float? ParseFloat(this IReadOnlyList<string> list, int index)
	{
		if (index >= 0 && index < list.Count && float.TryParse(list[index], out var result))
		{
			return result;
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Span<T> AsSpan<T>(this List<T>? list)
	{
		return CollectionsMarshal.AsSpan(list);
	}
}
