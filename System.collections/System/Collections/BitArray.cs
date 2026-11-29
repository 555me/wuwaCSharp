using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.X86;

namespace System.Collections;

[Serializable]
[TypeForwardedFrom("mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
public sealed class BitArray : ICollection, IEnumerable, ICloneable
{
	private sealed class BitArrayEnumeratorSimple : IEnumerator, ICloneable
	{
		private readonly BitArray _bitArray;

		private int _index;

		private readonly int _version;

		private bool _currentElement;

		public object Current
		{
			get
			{
				if ((uint)_index >= (uint)_bitArray.m_length)
				{
					throw GetInvalidOperationException(_index);
				}
				return _currentElement;
			}
		}

		internal BitArrayEnumeratorSimple(BitArray bitArray)
		{
			_bitArray = bitArray;
			_index = -1;
			_version = bitArray._version;
		}

		public object Clone()
		{
			return MemberwiseClone();
		}

		public bool MoveNext()
		{
			if (_version != _bitArray._version)
			{
				throw new InvalidOperationException(SR.InvalidOperation_EnumFailedVersion);
			}
			if (_index < _bitArray.m_length - 1)
			{
				_index++;
				_currentElement = _bitArray.Get(_index);
				return true;
			}
			_index = _bitArray.m_length;
			return false;
		}

		public void Reset()
		{
			if (_version != _bitArray._version)
			{
				throw new InvalidOperationException(SR.InvalidOperation_EnumFailedVersion);
			}
			_index = -1;
		}

		private InvalidOperationException GetInvalidOperationException(int index)
		{
			if (index == -1)
			{
				return new InvalidOperationException(SR.InvalidOperation_EnumNotStarted);
			}
			return new InvalidOperationException(SR.InvalidOperation_EnumEnded);
		}
	}

	private int[] m_array;

	private int m_length;

	private int _version;

	public bool this[int index]
	{
		get
		{
			return Get(index);
		}
		set
		{
			Set(index, value);
		}
	}

	public int Length
	{
		get
		{
			return m_length;
		}
		set
		{
			ArgumentOutOfRangeException.ThrowIfNegative(value, "value");
			int int32ArrayLengthFromBitLength = GetInt32ArrayLengthFromBitLength(value);
			if (int32ArrayLengthFromBitLength > m_array.Length || int32ArrayLengthFromBitLength + 256 < m_array.Length)
			{
				Array.Resize(ref m_array, int32ArrayLengthFromBitLength);
			}
			if (value > m_length)
			{
				int num = m_length - 1 >> 5;
				Div32Rem(m_length, out var remainder);
				if (remainder > 0)
				{
					m_array[num] &= (1 << remainder) - 1;
				}
				m_array.AsSpan(num + 1, int32ArrayLengthFromBitLength - num - 1).Clear();
			}
			m_length = value;
			_version++;
		}
	}

	public int Count => m_length;

	public object SyncRoot => this;

	public bool IsSynchronized => false;

	public bool IsReadOnly => false;

	public BitArray(int length)
		: this(length, defaultValue: false)
	{
	}

	public BitArray(int length, bool defaultValue)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(length, "length");
		m_array = new int[GetInt32ArrayLengthFromBitLength(length)];
		m_length = length;
		if (defaultValue)
		{
			Array.Fill(m_array, -1);
			Div32Rem(length, out var remainder);
			if (remainder > 0)
			{
				m_array[^1] = (1 << remainder) - 1;
			}
		}
		_version = 0;
	}

	public BitArray(byte[] bytes)
	{
		ArgumentNullException.ThrowIfNull(bytes, "bytes");
		if (bytes.Length > 268435455)
		{
			throw new ArgumentException(SR.Format(SR.Argument_ArrayTooLarge, 8), "bytes");
		}
		m_array = new int[GetInt32ArrayLengthFromByteLength(bytes.Length)];
		m_length = bytes.Length * 8;
		uint num = (uint)bytes.Length / 4u;
		ReadOnlySpan<byte> source = bytes;
		for (int i = 0; i < num; i++)
		{
			m_array[i] = BinaryPrimitives.ReadInt32LittleEndian(source);
			source = source.Slice(4);
		}
		int num2 = 0;
		switch (source.Length)
		{
		case 3:
			num2 = source[2] << 16;
			goto case 2;
		case 2:
			num2 |= source[1] << 8;
			goto case 1;
		case 1:
			m_array[num] = num2 | source[0];
			break;
		}
		_version = 0;
	}

	public BitArray(bool[] values)
	{
		ArgumentNullException.ThrowIfNull(values, "values");
		m_array = new int[GetInt32ArrayLengthFromBitLength(values.Length)];
		m_length = values.Length;
		uint num = 0u;
		if (values.Length >= Vector256<byte>.Count)
		{
			ref byte source = ref Unsafe.As<bool, byte>(ref MemoryMarshal.GetArrayDataReference(values));
			if (Vector512.IsHardwareAccelerated)
			{
				for (; num <= (uint)values.Length - Vector512<byte>.Count; num += (uint)Vector512<byte>.Count)
				{
					ulong num2 = Vector512.Equals(Vector512.LoadUnsafe(in source, num), Vector512<byte>.Zero).ExtractMostSignificantBits();
					m_array[num / 32] = (int)(~num2 & 0xFFFFFFFFu);
					m_array[num / 32 + 1] = (int)((~num2 >> 32) & 0xFFFFFFFFu);
				}
			}
			else if (Vector256.IsHardwareAccelerated)
			{
				for (; num <= (uint)values.Length - Vector256<byte>.Count; num += (uint)Vector256<byte>.Count)
				{
					uint num3 = Vector256.Equals(Vector256.LoadUnsafe(in source, num), Vector256<byte>.Zero).ExtractMostSignificantBits();
					m_array[num / 32] = (int)(~num3);
				}
			}
			else if (Vector128.IsHardwareAccelerated)
			{
				for (; num <= (uint)values.Length - (long)Vector128<byte>.Count * 2L; num += (uint)(Vector128<byte>.Count * 2))
				{
					uint num4 = Vector128.Equals(Vector128.LoadUnsafe(in source, num), Vector128<byte>.Zero).ExtractMostSignificantBits();
					uint num5 = Vector128.Equals(Vector128.LoadUnsafe(in source, num + (uint)Vector128<byte>.Count), Vector128<byte>.Zero).ExtractMostSignificantBits();
					m_array[num / 32] = (int)(~((num5 << 16) | num4));
				}
			}
		}
		for (; num < (uint)values.Length; num++)
		{
			if (values[num])
			{
				int num6 = Div32Rem((int)num, out var remainder);
				m_array[num6] |= 1 << remainder;
			}
		}
		_version = 0;
	}

	public BitArray(int[] values)
	{
		ArgumentNullException.ThrowIfNull(values, "values");
		if (values.Length > 67108863)
		{
			throw new ArgumentException(SR.Format(SR.Argument_ArrayTooLarge, 32), "values");
		}
		m_array = new int[values.Length];
		Array.Copy(values, m_array, values.Length);
		m_length = values.Length * 32;
		_version = 0;
	}

	public BitArray(BitArray bits)
	{
		ArgumentNullException.ThrowIfNull(bits, "bits");
		int int32ArrayLengthFromBitLength = GetInt32ArrayLengthFromBitLength(bits.m_length);
		m_array = new int[int32ArrayLengthFromBitLength];
		Array.Copy(bits.m_array, m_array, int32ArrayLengthFromBitLength);
		m_length = bits.m_length;
		_version = bits._version;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Get(int index)
	{
		if ((uint)index >= (uint)m_length)
		{
			ThrowArgumentOutOfRangeException(index);
		}
		return (m_array[index >> 5] & (1 << index)) != 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Set(int index, bool value)
	{
		if ((uint)index >= (uint)m_length)
		{
			ThrowArgumentOutOfRangeException(index);
		}
		int num = 1 << index;
		ref int reference = ref m_array[index >> 5];
		if (value)
		{
			reference |= num;
		}
		else
		{
			reference &= ~num;
		}
		_version++;
	}

	public void SetAll(bool value)
	{
		int int32ArrayLengthFromBitLength = GetInt32ArrayLengthFromBitLength(Length);
		Span<int> span = m_array.AsSpan(0, int32ArrayLengthFromBitLength);
		if (value)
		{
			span.Fill(-1);
			Div32Rem(m_length, out var remainder);
			if (remainder > 0)
			{
				span[span.Length - 1] &= (1 << remainder) - 1;
			}
		}
		else
		{
			span.Clear();
		}
		_version++;
	}

	public BitArray And(BitArray value)
	{
		ArgumentNullException.ThrowIfNull(value, "value");
		int[] array = m_array;
		int[] array2 = value.m_array;
		int int32ArrayLengthFromBitLength = GetInt32ArrayLengthFromBitLength(Length);
		if (Length != value.Length || (uint)int32ArrayLengthFromBitLength > (uint)array.Length || (uint)int32ArrayLengthFromBitLength > (uint)array2.Length)
		{
			throw new ArgumentException(SR.Arg_ArrayLengthsDiffer);
		}
		switch (int32ArrayLengthFromBitLength)
		{
		case 7:
			array[6] &= array2[6];
			goto case 6;
		case 6:
			array[5] &= array2[5];
			goto case 5;
		case 5:
			array[4] &= array2[4];
			goto case 4;
		case 4:
			array[3] &= array2[3];
			goto case 3;
		case 3:
			array[2] &= array2[2];
			goto case 2;
		case 2:
			array[1] &= array2[1];
			goto case 1;
		case 1:
			array[0] &= array2[0];
			break;
		default:
		{
			uint num = 0u;
			ref int arrayDataReference = ref MemoryMarshal.GetArrayDataReference(array);
			ref int arrayDataReference2 = ref MemoryMarshal.GetArrayDataReference(array2);
			if (Vector512.IsHardwareAccelerated && (uint)int32ArrayLengthFromBitLength >= Vector512<int>.Count)
			{
				for (; num < (uint)int32ArrayLengthFromBitLength - ((long)Vector512<int>.Count - 1L); num += (uint)Vector512<int>.Count)
				{
					(Vector512.LoadUnsafe(in arrayDataReference, num) & Vector512.LoadUnsafe(in arrayDataReference2, num)).StoreUnsafe(ref arrayDataReference, num);
				}
			}
			else if (Vector256.IsHardwareAccelerated && (uint)int32ArrayLengthFromBitLength >= Vector256<int>.Count)
			{
				for (; num < (uint)int32ArrayLengthFromBitLength - ((long)Vector256<int>.Count - 1L); num += (uint)Vector256<int>.Count)
				{
					(Vector256.LoadUnsafe(in arrayDataReference, num) & Vector256.LoadUnsafe(in arrayDataReference2, num)).StoreUnsafe(ref arrayDataReference, num);
				}
			}
			else if (Vector128.IsHardwareAccelerated && (uint)int32ArrayLengthFromBitLength >= Vector128<int>.Count)
			{
				for (; num < (uint)int32ArrayLengthFromBitLength - ((long)Vector128<int>.Count - 1L); num += (uint)Vector128<int>.Count)
				{
					(Vector128.LoadUnsafe(in arrayDataReference, num) & Vector128.LoadUnsafe(in arrayDataReference2, num)).StoreUnsafe(ref arrayDataReference, num);
				}
			}
			for (; num < (uint)int32ArrayLengthFromBitLength; num++)
			{
				array[num] &= array2[num];
			}
			break;
		}
		case 0:
			break;
		}
		_version++;
		return this;
	}

	public BitArray Or(BitArray value)
	{
		ArgumentNullException.ThrowIfNull(value, "value");
		int[] array = m_array;
		int[] array2 = value.m_array;
		int int32ArrayLengthFromBitLength = GetInt32ArrayLengthFromBitLength(Length);
		if (Length != value.Length || (uint)int32ArrayLengthFromBitLength > (uint)array.Length || (uint)int32ArrayLengthFromBitLength > (uint)array2.Length)
		{
			throw new ArgumentException(SR.Arg_ArrayLengthsDiffer);
		}
		switch (int32ArrayLengthFromBitLength)
		{
		case 7:
			array[6] |= array2[6];
			goto case 6;
		case 6:
			array[5] |= array2[5];
			goto case 5;
		case 5:
			array[4] |= array2[4];
			goto case 4;
		case 4:
			array[3] |= array2[3];
			goto case 3;
		case 3:
			array[2] |= array2[2];
			goto case 2;
		case 2:
			array[1] |= array2[1];
			goto case 1;
		case 1:
			array[0] |= array2[0];
			break;
		default:
		{
			uint num = 0u;
			ref int arrayDataReference = ref MemoryMarshal.GetArrayDataReference(array);
			ref int arrayDataReference2 = ref MemoryMarshal.GetArrayDataReference(array2);
			if (Vector512.IsHardwareAccelerated && (uint)int32ArrayLengthFromBitLength >= Vector512<int>.Count)
			{
				for (; num < (uint)int32ArrayLengthFromBitLength - ((long)Vector512<int>.Count - 1L); num += (uint)Vector512<int>.Count)
				{
					(Vector512.LoadUnsafe(in arrayDataReference, num) | Vector512.LoadUnsafe(in arrayDataReference2, num)).StoreUnsafe(ref arrayDataReference, num);
				}
			}
			else if (Vector256.IsHardwareAccelerated && (uint)int32ArrayLengthFromBitLength >= Vector256<int>.Count)
			{
				for (; num < (uint)int32ArrayLengthFromBitLength - ((long)Vector256<int>.Count - 1L); num += (uint)Vector256<int>.Count)
				{
					(Vector256.LoadUnsafe(in arrayDataReference, num) | Vector256.LoadUnsafe(in arrayDataReference2, num)).StoreUnsafe(ref arrayDataReference, num);
				}
			}
			else if (Vector128.IsHardwareAccelerated && (uint)int32ArrayLengthFromBitLength >= Vector128<int>.Count)
			{
				for (; num < (uint)int32ArrayLengthFromBitLength - ((long)Vector128<int>.Count - 1L); num += (uint)Vector128<int>.Count)
				{
					(Vector128.LoadUnsafe(in arrayDataReference, num) | Vector128.LoadUnsafe(in arrayDataReference2, num)).StoreUnsafe(ref arrayDataReference, num);
				}
			}
			for (; num < (uint)int32ArrayLengthFromBitLength; num++)
			{
				array[num] |= array2[num];
			}
			break;
		}
		case 0:
			break;
		}
		_version++;
		return this;
	}

	public BitArray Xor(BitArray value)
	{
		ArgumentNullException.ThrowIfNull(value, "value");
		int[] array = m_array;
		int[] array2 = value.m_array;
		int int32ArrayLengthFromBitLength = GetInt32ArrayLengthFromBitLength(Length);
		if (Length != value.Length || (uint)int32ArrayLengthFromBitLength > (uint)array.Length || (uint)int32ArrayLengthFromBitLength > (uint)array2.Length)
		{
			throw new ArgumentException(SR.Arg_ArrayLengthsDiffer);
		}
		switch (int32ArrayLengthFromBitLength)
		{
		case 7:
			array[6] ^= array2[6];
			goto case 6;
		case 6:
			array[5] ^= array2[5];
			goto case 5;
		case 5:
			array[4] ^= array2[4];
			goto case 4;
		case 4:
			array[3] ^= array2[3];
			goto case 3;
		case 3:
			array[2] ^= array2[2];
			goto case 2;
		case 2:
			array[1] ^= array2[1];
			goto case 1;
		case 1:
			array[0] ^= array2[0];
			break;
		default:
		{
			uint num = 0u;
			ref int arrayDataReference = ref MemoryMarshal.GetArrayDataReference(array);
			ref int arrayDataReference2 = ref MemoryMarshal.GetArrayDataReference(array2);
			if (Vector512.IsHardwareAccelerated && (uint)int32ArrayLengthFromBitLength >= Vector512<int>.Count)
			{
				for (; num < (uint)int32ArrayLengthFromBitLength - ((long)Vector512<int>.Count - 1L); num += (uint)Vector512<int>.Count)
				{
					(Vector512.LoadUnsafe(in arrayDataReference, num) ^ Vector512.LoadUnsafe(in arrayDataReference2, num)).StoreUnsafe(ref arrayDataReference, num);
				}
			}
			else if (Vector256.IsHardwareAccelerated && (uint)int32ArrayLengthFromBitLength >= Vector256<int>.Count)
			{
				for (; num < (uint)int32ArrayLengthFromBitLength - ((long)Vector256<int>.Count - 1L); num += (uint)Vector256<int>.Count)
				{
					(Vector256.LoadUnsafe(in arrayDataReference, num) ^ Vector256.LoadUnsafe(in arrayDataReference2, num)).StoreUnsafe(ref arrayDataReference, num);
				}
			}
			else if (Vector128.IsHardwareAccelerated && (uint)int32ArrayLengthFromBitLength >= Vector128<int>.Count)
			{
				for (; num < (uint)int32ArrayLengthFromBitLength - ((long)Vector128<int>.Count - 1L); num += (uint)Vector128<int>.Count)
				{
					(Vector128.LoadUnsafe(in arrayDataReference, num) ^ Vector128.LoadUnsafe(in arrayDataReference2, num)).StoreUnsafe(ref arrayDataReference, num);
				}
			}
			for (; num < (uint)int32ArrayLengthFromBitLength; num++)
			{
				array[num] ^= array2[num];
			}
			break;
		}
		case 0:
			break;
		}
		_version++;
		return this;
	}

	public BitArray Not()
	{
		int[] array = m_array;
		int int32ArrayLengthFromBitLength = GetInt32ArrayLengthFromBitLength(Length);
		switch (int32ArrayLengthFromBitLength)
		{
		case 7:
			array[6] = ~array[6];
			goto case 6;
		case 6:
			array[5] = ~array[5];
			goto case 5;
		case 5:
			array[4] = ~array[4];
			goto case 4;
		case 4:
			array[3] = ~array[3];
			goto case 3;
		case 3:
			array[2] = ~array[2];
			goto case 2;
		case 2:
			array[1] = ~array[1];
			goto case 1;
		case 1:
			array[0] = ~array[0];
			break;
		default:
		{
			uint num = 0u;
			ref int arrayDataReference = ref MemoryMarshal.GetArrayDataReference(array);
			if (Vector512.IsHardwareAccelerated && (uint)int32ArrayLengthFromBitLength >= Vector512<int>.Count)
			{
				for (; num < (uint)int32ArrayLengthFromBitLength - ((long)Vector512<int>.Count - 1L); num += (uint)Vector512<int>.Count)
				{
					(~Vector512.LoadUnsafe(in arrayDataReference, num)).StoreUnsafe(ref arrayDataReference, num);
				}
			}
			else if (Vector256.IsHardwareAccelerated && (uint)int32ArrayLengthFromBitLength >= Vector256<int>.Count)
			{
				for (; num < (uint)int32ArrayLengthFromBitLength - ((long)Vector256<int>.Count - 1L); num += (uint)Vector256<int>.Count)
				{
					(~Vector256.LoadUnsafe(in arrayDataReference, num)).StoreUnsafe(ref arrayDataReference, num);
				}
			}
			else if (Vector128.IsHardwareAccelerated && (uint)int32ArrayLengthFromBitLength >= Vector128<int>.Count)
			{
				for (; num < (uint)int32ArrayLengthFromBitLength - ((long)Vector128<int>.Count - 1L); num += (uint)Vector128<int>.Count)
				{
					(~Vector128.LoadUnsafe(in arrayDataReference, num)).StoreUnsafe(ref arrayDataReference, num);
				}
			}
			for (; num < (uint)int32ArrayLengthFromBitLength; num++)
			{
				array[num] = ~array[num];
			}
			break;
		}
		case 0:
			break;
		}
		_version++;
		return this;
	}

	public BitArray RightShift(int count)
	{
		if (count <= 0)
		{
			ArgumentOutOfRangeException.ThrowIfNegative(count, "count");
			_version++;
			return this;
		}
		int num = 0;
		int int32ArrayLengthFromBitLength = GetInt32ArrayLengthFromBitLength(m_length);
		if (count < m_length)
		{
			int num2 = Div32Rem(count, out var remainder);
			Div32Rem(m_length, out var remainder2);
			if (remainder == 0)
			{
				uint num3 = uint.MaxValue >> 32 - remainder2;
				m_array[int32ArrayLengthFromBitLength - 1] &= (int)num3;
				Array.Copy(m_array, num2, m_array, 0, int32ArrayLengthFromBitLength - num2);
				num = int32ArrayLengthFromBitLength - num2;
			}
			else
			{
				int num4 = int32ArrayLengthFromBitLength - 1;
				while (num2 < num4)
				{
					uint num5 = (uint)m_array[num2] >> remainder;
					int num6 = m_array[++num2] << 32 - remainder;
					m_array[num++] = num6 | (int)num5;
				}
				uint num7 = uint.MaxValue >> 32 - remainder2;
				num7 &= (uint)m_array[num2];
				m_array[num++] = (int)(num7 >> remainder);
			}
		}
		m_array.AsSpan(num, int32ArrayLengthFromBitLength - num).Clear();
		_version++;
		return this;
	}

	public BitArray LeftShift(int count)
	{
		if (count <= 0)
		{
			ArgumentOutOfRangeException.ThrowIfNegative(count, "count");
			_version++;
			return this;
		}
		int num2;
		if (count < m_length)
		{
			int num = m_length - 1 >> 5;
			num2 = Div32Rem(count, out var remainder);
			if (remainder == 0)
			{
				Array.Copy(m_array, 0, m_array, num2, num + 1 - num2);
			}
			else
			{
				int num3 = num - num2;
				while (num3 > 0)
				{
					int num4 = m_array[num3] << remainder;
					uint num5 = (uint)m_array[--num3] >> 32 - remainder;
					m_array[num] = num4 | (int)num5;
					num--;
				}
				m_array[num] = m_array[num3] << remainder;
			}
		}
		else
		{
			num2 = GetInt32ArrayLengthFromBitLength(m_length);
		}
		m_array.AsSpan(0, num2).Clear();
		_version++;
		return this;
	}

	public unsafe void CopyTo(Array array, int index)
	{
		ArgumentNullException.ThrowIfNull(array, "array");
		ArgumentOutOfRangeException.ThrowIfNegative(index, "index");
		if (array.Rank != 1)
		{
			throw new ArgumentException(SR.Arg_RankMultiDimNotSupported, "array");
		}
		if (array is int[] array2)
		{
			if (array.Length - index < GetInt32ArrayLengthFromBitLength(m_length))
			{
				throw new ArgumentException(SR.Argument_InvalidOffLen);
			}
			int num = Div32Rem(m_length, out var remainder);
			Array.Copy(m_array, 0, array2, index, num);
			if (remainder > 0)
			{
				array2[index + num] = m_array[num] & ((1 << remainder) - 1);
			}
			return;
		}
		if (array is byte[] array3)
		{
			int num2 = GetByteArrayLengthFromBitLength(m_length);
			if (array.Length - index < num2)
			{
				throw new ArgumentException(SR.Argument_InvalidOffLen);
			}
			uint num3 = (uint)(m_length & 7);
			if (num3 != 0)
			{
				num2--;
			}
			Span<byte> destination = array3.AsSpan(index);
			int num4 = Div4Rem(num2, out var remainder2);
			for (int i = 0; i < num4; i++)
			{
				BinaryPrimitives.WriteInt32LittleEndian(destination, m_array[i]);
				destination = destination.Slice(4);
			}
			if (num3 != 0)
			{
				destination[remainder2] = (byte)((m_array[num4] >> remainder2 * 8) & ((1 << (int)num3) - 1));
			}
			switch (remainder2)
			{
			default:
				return;
			case 3:
				destination[2] = (byte)(m_array[num4] >> 16);
				goto case 2;
			case 2:
				destination[1] = (byte)(m_array[num4] >> 8);
				break;
			case 1:
				break;
			}
			destination[0] = (byte)m_array[num4];
			return;
		}
		if (array is bool[] array4)
		{
			if (array.Length - index < m_length)
			{
				throw new ArgumentException(SR.Argument_InvalidOffLen);
			}
			uint num5 = 0u;
			if (m_length >= 32)
			{
				Vector128<byte> vector = Vector128.Create(0L, 72340172838076673L).AsByte();
				Vector128<byte> vector2 = Vector128.Create(144680345676153346L, 217020518514230019L).AsByte();
				if (Avx512F.IsSupported && (uint)m_length >= Vector512<byte>.Count)
				{
					Vector256<byte> upper = Vector256.Create(289360691352306692L, 361700864190383365L, 434041037028460038L, 506381209866536711L).AsByte();
					Vector512<byte> mask = Vector512.Create(Vector256.Create(vector, vector2), upper);
					Vector512<byte> right = Vector512.Create(9241421688590303745uL).AsByte();
					Vector512<byte> right2 = Vector512.Create((byte)1);
					fixed (bool* ptr = &array4[index])
					{
						for (; num5 + Vector512<byte>.Count <= (uint)m_length; num5 += (uint)Vector512<byte>.Count)
						{
							Vector512<byte> source = Avx512BW.Min(Avx512F.And(Avx512BW.Shuffle(Vector512.Create((ulong)((uint)m_array[num5 / 32] + ((long)m_array[num5 / 32 + 1] << 32))).AsByte(), mask), right), right2);
							Avx512F.Store((byte*)(ptr + num5), source);
						}
					}
				}
				else if (Avx2.IsSupported && (uint)m_length >= Vector256<byte>.Count)
				{
					Vector256<byte> mask2 = Vector256.Create(vector, vector2);
					Vector256<byte> right3 = Vector256.Create(9241421688590303745uL).AsByte();
					Vector256<byte> right4 = Vector256.Create((byte)1);
					fixed (bool* ptr2 = &array4[index])
					{
						for (; num5 + Vector256<byte>.Count <= (uint)m_length; num5 += (uint)Vector256<byte>.Count)
						{
							Vector256<byte> source2 = Avx2.Min(Avx2.And(Avx2.Shuffle(Vector256.Create(m_array[num5 / 32]).AsByte(), mask2), right3), right4);
							Avx.Store((byte*)(ptr2 + num5), source2);
						}
					}
				}
				else if (Ssse3.IsSupported && (uint)m_length >= (long)Vector512<byte>.Count * 2L)
				{
					Vector128<byte> mask3 = vector;
					Vector128<byte> mask4 = vector2;
					Vector128<byte> right5 = Vector128.Create((byte)1);
					Vector128<byte> right6 = (BitConverter.IsLittleEndian ? Vector128.Create(9241421688590303745uL).AsByte() : Vector128.Create(72624976668147840L).AsByte());
					fixed (bool* ptr3 = &array4[index])
					{
						for (; num5 + (long)Vector128<byte>.Count * 2L <= (uint)m_length; num5 += (uint)(Vector128<byte>.Count * 2))
						{
							Vector128<int> vector3 = Vector128.CreateScalarUnsafe(m_array[num5 / 32]);
							Vector128<byte> source3 = Sse2.Min(Sse2.And(Ssse3.Shuffle(vector3.AsByte(), mask3), right6), right5);
							Sse2.Store((byte*)(ptr3 + num5), source3);
							Vector128<byte> source4 = Sse2.Min(Sse2.And(Ssse3.Shuffle(vector3.AsByte(), mask4), right6), right5);
							Sse2.Store((byte*)(ptr3 + num5 + Vector128<byte>.Count), source4);
						}
					}
				}
				else if (AdvSimd.Arm64.IsSupported)
				{
					Vector128<byte> right7 = Vector128.Create((byte)1);
					Vector128<byte> right8 = (BitConverter.IsLittleEndian ? Vector128.Create(9241421688590303745uL).AsByte() : Vector128.Create(72624976668147840L).AsByte());
					fixed (bool* ptr4 = &array4[index])
					{
						for (; num5 + (long)Vector128<byte>.Count * 2L <= (uint)m_length; num5 += (uint)(Vector128<byte>.Count * 2))
						{
							int value = m_array[num5 / 32];
							if (!BitConverter.IsLittleEndian)
							{
								value = BinaryPrimitives.ReverseEndianness(value);
							}
							Vector128<byte> vector4 = Vector128.Create(value).AsByte();
							Vector128<byte> vector5 = AdvSimd.Arm64.ZipLow(vector4, vector4);
							Vector128<byte> vector6 = AdvSimd.Arm64.ZipLow(vector5, vector5);
							Vector128<byte> value2 = AdvSimd.Min(AdvSimd.And(AdvSimd.Arm64.ZipLow(vector6, vector6), right8), right7);
							Vector128<byte> value3 = AdvSimd.Min(AdvSimd.And(AdvSimd.Arm64.ZipHigh(vector6, vector6), right8), right7);
							AdvSimd.Arm64.StorePair((byte*)(ptr4 + num5), value2, value3);
						}
					}
				}
			}
			for (; num5 < (uint)m_length; num5++)
			{
				int num6 = Div32Rem((int)num5, out var remainder3);
				array4[index + (int)num5] = ((m_array[num6] >> remainder3) & 1) != 0;
			}
			return;
		}
		throw new ArgumentException(SR.Arg_BitArrayTypeUnsupported, "array");
	}

	public bool HasAllSet()
	{
		Div32Rem(m_length, out var remainder);
		int num = GetInt32ArrayLengthFromBitLength(m_length);
		if (remainder != 0)
		{
			num--;
		}
		if (m_array.AsSpan(0, num).ContainsAnyExcept(-1))
		{
			return false;
		}
		if (remainder == 0)
		{
			return true;
		}
		int num2 = (1 << remainder) - 1;
		return (m_array[num] & num2) == num2;
	}

	public bool HasAnySet()
	{
		Div32Rem(m_length, out var remainder);
		int num = GetInt32ArrayLengthFromBitLength(m_length);
		if (remainder != 0)
		{
			num--;
		}
		if (m_array.AsSpan(0, num).ContainsAnyExcept(0))
		{
			return true;
		}
		if (remainder == 0)
		{
			return false;
		}
		return (m_array[num] & ((1 << remainder) - 1)) != 0;
	}

	public object Clone()
	{
		return new BitArray(this);
	}

	public IEnumerator GetEnumerator()
	{
		return new BitArrayEnumeratorSimple(this);
	}

	private static int GetInt32ArrayLengthFromBitLength(int n)
	{
		return n - 1 + 32 >>> 5;
	}

	private static int GetInt32ArrayLengthFromByteLength(int n)
	{
		return n - 1 + 4 >>> 2;
	}

	private static int GetByteArrayLengthFromBitLength(int n)
	{
		return n - 1 + 8 >>> 3;
	}

	private static int Div32Rem(int number, out int remainder)
	{
		uint result = (uint)number / 32u;
		remainder = number & 0x1F;
		return (int)result;
	}

	private static int Div4Rem(int number, out int remainder)
	{
		uint result = (uint)number / 4u;
		remainder = number & 3;
		return (int)result;
	}

	private static void ThrowArgumentOutOfRangeException(int index)
	{
		throw new ArgumentOutOfRangeException("index", index, SR.ArgumentOutOfRange_IndexMustBeLess);
	}
}
