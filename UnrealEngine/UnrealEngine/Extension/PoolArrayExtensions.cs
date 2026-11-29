using System;
using System.Buffers;
using System.Collections.Generic;

namespace UnrealEngine.Extension;

public static class PoolArrayExtensions
{
	private static void ToSharedArray<TSource>(IEnumerable<TSource> source, out TSource[] array, out int length)
	{
		if (source is ICollection<TSource> { Count: var count } collection)
		{
			length = count;
			if (count == 0)
			{
				array = Array.Empty<TSource>();
				return;
			}
			array = ArrayPool<TSource>.Shared.Rent(count);
			collection.CopyTo(array, 0);
		}
		else
		{
			SegmentedArrayBuilder<TSource>.ScratchBuffer buffer = default;
			SegmentedArrayBuilder<TSource> segmentedArrayBuilder = new SegmentedArrayBuilder<TSource>(buffer);
			segmentedArrayBuilder.AddNonICollectionRangeInlined(source);
			length = segmentedArrayBuilder.Count;
			array = segmentedArrayBuilder.ToSharedArray();
			segmentedArrayBuilder.Dispose();
		}
	}

	public static PoolArray<TSource> ToPoolArray<TSource>(this IEnumerable<TSource> source)
	{
		if (source == null)
		{
			throw new ArgumentNullException();
		}
		ToSharedArray(source, out TSource[] array, out int length);
		return new PoolArray<TSource>(array, length);
	}
}
