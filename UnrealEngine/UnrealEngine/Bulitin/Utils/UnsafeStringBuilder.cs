using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using UnrealEngine.Utils;

namespace UnrealEngine.Bulitin.Utils;

public class UnsafeStringBuilder : IDisposable
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	[InterpolatedStringHandler]
	public struct AppendInterpolatedStringHandler
	{
		internal readonly UnsafeStringBuilder StringBuilder;

		public AppendInterpolatedStringHandler(int literalLength, int formattedCount, UnsafeStringBuilder stringBuilder)
		{
			StringBuilder = stringBuilder;
			stringBuilder.EnsureCapacity(Math.Max(256, literalLength + formattedCount * 11));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendLiteral(string value)
		{
			StringBuilder.Append(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted(char value)
		{
			StringBuilder.Append(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted(int value)
		{
			StringBuilder.AppendFormattable(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted(uint value)
		{
			StringBuilder.AppendFormattable(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted(long value)
		{
			StringBuilder.AppendFormattable(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted(ulong value)
		{
			StringBuilder.AppendFormattable(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted(float value)
		{
			StringBuilder.AppendFormattable(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted(double value)
		{
			StringBuilder.AppendFormattable(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted<T>(T value)
		{
			StringBuilder.Append(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted(ReadOnlySpan<char> value)
		{
			StringBuilder.Append(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted(UnsafeStringBuilder? value)
		{
			StringBuilder.Append(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted(string? value)
		{
			StringBuilder.Append(value);
		}
	}

	private const int SIZE = 2;

	private unsafe char* _buffer;

	private int _length;

	private int _capacity;

	public int Length => _length;

	public int Capacity => _capacity;

	public unsafe char* GetBuffer()
	{
		return _buffer;
	}

	public UnsafeStringBuilder(int capacity)
	{
		if (capacity < 0)
		{
			throw new ArgumentOutOfRangeException("capacity");
		}
		if (capacity > 0)
		{
			EnsureCapacity(capacity);
		}
	}

	public unsafe void EnsureCapacity(int capacity)
	{
		if (_capacity < capacity)
		{
			nuint num = Math.Max((nuint)_capacity * (nuint)2u, (nuint)capacity);
			if (num > 2147483646)
			{
				num = 2147483646u;
			}
			_buffer = (char*)BuiltinUtils.Realloc(_buffer, (num + 1) * 2);
			_capacity = (int)num;
			_buffer[_length] = '\0';
		}
	}

	public unsafe void Clear()
	{
		_length = 0;
		if (_buffer != null)
		{
			*_buffer = '\0';
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe UnsafeStringBuilder Append(char c)
	{
		EnsureCapacity(_length + 1);
		if (_length < _capacity)
		{
			_buffer[_length++] = c;
			_buffer[_length] = '\0';
		}
		return this;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UnsafeStringBuilder AppendLine()
	{
		return Append('\n');
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UnsafeStringBuilder AppendLine(string? s)
	{
		Append(s);
		return Append('\n');
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UnsafeStringBuilder Append(string? s)
	{
		if (s == null || s.Length == 0)
		{
			return this;
		}
		return Append((ReadOnlySpan<char>)s);
	}

	public unsafe UnsafeStringBuilder Append(ReadOnlySpan<char> value)
	{
		if (value.Length == 0)
		{
			return this;
		}
		int length = value.Length;
		EnsureCapacity(_length + length);
		length = Math.Min(length, _capacity - _length);
		fixed (char* src = value)
		{
			BuiltinUtils.Memcpy(_buffer + _length, src, (nuint)length * (nuint)2u);
		}
		_length += length;
		_buffer[_length] = '\0';
		return this;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe UnsafeStringBuilder Append(UnsafeStringBuilder? value)
	{
		if (value != null && value.Length != 0)
		{
			return Append(new ReadOnlySpan<char>(value.GetBuffer(), value.Length));
		}
		return this;
	}

	public UnsafeStringBuilder Append<T>(T value)
	{
		if (value == null)
		{
			return this;
		}
		return Append(value.ToString());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UnsafeStringBuilder Append(int value)
	{
		return AppendFormattable(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UnsafeStringBuilder Append(uint value)
	{
		return AppendFormattable(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UnsafeStringBuilder Append(long value)
	{
		return AppendFormattable(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UnsafeStringBuilder Append(ulong value)
	{
		return AppendFormattable(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UnsafeStringBuilder Append(float value)
	{
		return AppendFormattable(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UnsafeStringBuilder Append(double value)
	{
		return AppendFormattable(value);
	}

	public unsafe UnsafeStringBuilder AppendFormattable<T>(T value) where T : ISpanFormattable
	{
		T val;
		for (int i = 0; i < 2; i++)
		{
			if (_buffer != null)
			{
				Span<char> destination = new Span<char>(_buffer + _length, _capacity - _length);
				ref T reference = ref value;
				val = default;
				if (val == null)
				{
					val = reference;
					reference = ref val;
				}
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				if (reference.TryFormat(destination, out var charsWritten, default, invariantCulture))
				{
					_length += charsWritten;
					_buffer[_length] = '\0';
					return this;
				}
			}
			long num = Math.Max((long)_capacity * 2L, 16L);
			EnsureCapacity((int)((num >= int.MaxValue) ? 2147483646 : num));
		}
		ref T reference2 = ref value;
		val = default;
		if (val == null)
		{
			val = reference2;
			reference2 = ref val;
		}
		CultureInfo invariantCulture2 = CultureInfo.InvariantCulture;
		return Append(reference2.ToString(null, invariantCulture2));
	}

	public unsafe UnsafeStringBuilder RemoveLast(int length = 1)
	{
		if (_length == 0)
		{
			return this;
		}
		ArgumentOutOfRangeException.ThrowIfNegative(length, "length");
		if (length > _length)
		{
			throw new ArgumentOutOfRangeException("length");
		}
		_buffer[_length - length] = '\0';
		_length -= length;
		return this;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UnsafeStringBuilder Append([InterpolatedStringHandlerArgument("")] ref AppendInterpolatedStringHandler handler)
	{
		return this;
	}

	public unsafe override string ToString()
	{
		if (_buffer == null || _length <= 0)
		{
			return string.Empty;
		}
		return new string(_buffer, 0, _length);
	}

	public void Dispose()
	{
		OnDispose();
		GC.SuppressFinalize(this);
	}

	~UnsafeStringBuilder()
	{
		OnDispose();
	}

	private unsafe void OnDispose()
	{
		if (_buffer != null)
		{
			BuiltinUtils.Free(_buffer);
			_buffer = null;
			_length = 0;
			_capacity = 0;
		}
	}
}
