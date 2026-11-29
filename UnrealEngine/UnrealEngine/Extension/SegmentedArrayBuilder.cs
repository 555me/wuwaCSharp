using System;
using System.Buffers;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UnrealEngine.Extension;

internal ref struct SegmentedArrayBuilder<T>
{
	[InlineArray(27)]
	private struct Arrays
	{
		private T[] _values;
	}

	[InlineArray(8)]
	public struct ScratchBuffer
	{
		private T _item;
	}

	private const int ScratchBufferSize = 8;

	private const int MinimumRentSize = 16;

	private Arrays _segments;

	private Span<T> _firstSegment;

	private Span<T> _currentSegment;

	private int _segmentsCount;

	private int _countInFinishedSegments;

	private int _countInCurrentSegment;

	public readonly int Count => checked(_countInFinishedSegments + _countInCurrentSegment);

	public SegmentedArrayBuilder(Span<T> scratchBuffer)
	{
		_segments = default;
		_segmentsCount = 0;
		_countInFinishedSegments = 0;
		_countInCurrentSegment = 0;
		_currentSegment = (_firstSegment = scratchBuffer);
	}

	public void Dispose()
	{
		int segmentsCount = _segmentsCount;
		if (segmentsCount != 0)
		{
			ReturnArrays(segmentsCount);
		}
	}

	private void ReturnArrays(int segmentsCount)
	{
		ReadOnlySpan<T[]> readOnlySpan = _segments;
		if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
		{
			segmentsCount--;
			ReadOnlySpan<T[]> readOnlySpan2 = readOnlySpan.Slice(0, segmentsCount);
			for (int i = 0; i < readOnlySpan2.Length; i++)
			{
				T[] array = readOnlySpan2[i];
				Array.Clear(array);
				ArrayPool<T>.Shared.Return(array);
			}
			T[] array2 = readOnlySpan[segmentsCount];
			Array.Clear(array2, 0, _countInCurrentSegment);
			ArrayPool<T>.Shared.Return(array2);
			return;
		}
		for (int j = 0; j < readOnlySpan.Length; j++)
		{
			T[] array3 = readOnlySpan[j];
			if (array3 != null)
			{
				ArrayPool<T>.Shared.Return(array3);
				continue;
			}
			break;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal void AddNonICollectionRangeInlined(IEnumerable<T> source)
	{
		Span<T> currentSegment = _currentSegment;
		int num = _countInCurrentSegment;
		foreach (T item in source)
		{
			if ((uint)num < (uint)currentSegment.Length)
			{
				currentSegment[num] = item;
				num++;
				continue;
			}
			Expand();
			currentSegment = _currentSegment;
			currentSegment[0] = item;
			num = 1;
		}
		_countInCurrentSegment = num;
	}

	internal readonly T[] ToSharedArray()
	{
		int count = Count;
		T[] array;
		if (count != 0)
		{
			array = ArrayPool<T>.Shared.Rent(count);
			ToSpanInlined(array);
		}
		else
		{
			array = Array.Empty<T>();
		}
		return array;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private readonly void ToSpanInlined(Span<T> destination)
	{
		int segmentsCount = _segmentsCount;
		if (segmentsCount != 0)
		{
			ReadOnlySpan<T> readOnlySpan = _firstSegment;
			readOnlySpan.CopyTo(destination);
			destination = destination.Slice(readOnlySpan.Length);
			segmentsCount--;
			if (segmentsCount != 0)
			{
				ReadOnlySpan<T[]> readOnlySpan2 = ((ReadOnlySpan<T[]>)_segments).Slice(0, segmentsCount);
				for (int i = 0; i < readOnlySpan2.Length; i++)
				{
					ReadOnlySpan<T> readOnlySpan3 = readOnlySpan2[i];
					readOnlySpan3.CopyTo(destination);
					destination = destination.Slice(readOnlySpan3.Length);
				}
			}
		}
		_currentSegment.Slice(0, _countInCurrentSegment).CopyTo(destination);
	}

	private void Expand(int minimumRequired = 16)
	{
		if (minimumRequired < 16)
		{
			minimumRequired = 16;
		}
		int length = _currentSegment.Length;
		checked
		{
			_countInFinishedSegments += length;
			if (_countInFinishedSegments > Array.MaxLength)
			{
				throw new OutOfMemoryException();
			}
		}
		int minimumLength = (int)Math.Min(Math.Max(minimumRequired, (long)length * 2L), Array.MaxLength);
		_currentSegment = (_segments[_segmentsCount] = ArrayPool<T>.Shared.Rent(minimumLength));
		_segmentsCount++;
	}
}
