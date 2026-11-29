using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Runtime.InteropServices.Marshalling;

[StructLayout(LayoutKind.Explicit)]
public struct ComVariant : IDisposable
{
	private struct TypeUnion
	{
		public ushort _vt;

		public ushort _wReserved1;

		public ushort _wReserved2;

		public ushort _wReserved3;

		public UnionTypes _unionTypes;
	}

	private struct Record
	{
		public nint _record;

		public nint _recordInfo;
	}

	private struct Blob
	{
		public int _size;

		public nint _data;
	}

	private struct Vector<T> where T : unmanaged
	{
		public int _numElements;

		public unsafe T* _data;

		public unsafe Span<T> AsSpan()
		{
			return new Span<T>(_data, _numElements);
		}
	}

	private struct VersionedStream
	{
		public Guid _version;

		public nint _stream;
	}

	private struct ClipboardData
	{
		public uint _size;

		public int _format;

		public nint _data;
	}

	[StructLayout(LayoutKind.Explicit)]
	private struct UnionTypes
	{
		[FieldOffset(0)]
		public sbyte _i1;

		[FieldOffset(0)]
		public short _i2;

		[FieldOffset(0)]
		public int _i4;

		[FieldOffset(0)]
		public long _i8;

		[FieldOffset(0)]
		public byte _ui1;

		[FieldOffset(0)]
		public ushort _ui2;

		[FieldOffset(0)]
		public uint _ui4;

		[FieldOffset(0)]
		public ulong _ui8;

		[FieldOffset(0)]
		public int _int;

		[FieldOffset(0)]
		public uint _uint;

		[FieldOffset(0)]
		public short _bool;

		[FieldOffset(0)]
		public int _error;

		[FieldOffset(0)]
		public float _r4;

		[FieldOffset(0)]
		public double _r8;

		[FieldOffset(0)]
		public long _cy;

		[FieldOffset(0)]
		public double _date;

		[FieldOffset(0)]
		public nint _bstr;

		[FieldOffset(0)]
		public nint _unknown;

		[FieldOffset(0)]
		public nint _dispatch;

		[FieldOffset(0)]
		public nint _pvarVal;

		[FieldOffset(0)]
		public nint _byref;

		[FieldOffset(0)]
		public Record _record;

		[FieldOffset(0)]
		public Blob _blob;

		[FieldOffset(0)]
		public unsafe VersionedStream* _versionedStream;

		[FieldOffset(0)]
		public unsafe ClipboardData* clipboardData;
	}

	[FieldOffset(0)]
	private TypeUnion _typeUnion;

	[FieldOffset(0)]
	private decimal _decimal;

	public static ComVariant Null { get; } = new ComVariant
	{
		VarType = VarEnum.VT_NULL
	};

	public VarEnum VarType
	{
		readonly get
		{
			return (VarEnum)_typeUnion._vt;
		}
		private set
		{
			_typeUnion._vt = (ushort)value;
		}
	}

	public unsafe void Dispose()
	{
		if (VarType == VarEnum.VT_BSTR)
		{
			Marshal.FreeBSTR(_typeUnion._unionTypes._bstr);
		}
		else
		{
			if (VarType.HasFlag(VarEnum.VT_ARRAY))
			{
				throw new PlatformNotSupportedException(SR.ComVariant_SafeArray_PlatformNotSupported);
			}
			if (VarType == VarEnum.VT_UNKNOWN || VarType == VarEnum.VT_DISPATCH)
			{
				if (_typeUnion._unionTypes._unknown != IntPtr.Zero)
				{
					Marshal.Release(_typeUnion._unionTypes._unknown);
				}
			}
			else if (VarType == VarEnum.VT_RECORD)
			{
				if (_typeUnion._unionTypes._record._recordInfo != IntPtr.Zero)
				{
					if (_typeUnion._unionTypes._record._record != IntPtr.Zero)
					{
						Marshal.ThrowExceptionForHR(((delegate* unmanaged<nint, nint, int>)(*(IntPtr*)((nint)(*(IntPtr*)_typeUnion._unionTypes._record._recordInfo) + (nint)4 * (nint)sizeof(void*))))(_typeUnion._unionTypes._record._recordInfo, _typeUnion._unionTypes._record._record));
					}
					Marshal.Release(_typeUnion._unionTypes._record._recordInfo);
				}
			}
			else if (VarType == VarEnum.VT_LPSTR || VarType == VarEnum.VT_LPWSTR || VarType == VarEnum.VT_CLSID)
			{
				Marshal.FreeCoTaskMem(_typeUnion._unionTypes._byref);
			}
			else if (VarType == VarEnum.VT_BLOB || VarType == VarEnum.VT_BLOB_OBJECT)
			{
				Marshal.FreeCoTaskMem(_typeUnion._unionTypes._blob._data);
			}
			else if (VarType == VarEnum.VT_STREAM || VarType == VarEnum.VT_STREAMED_OBJECT || VarType == VarEnum.VT_STORAGE || VarType == VarEnum.VT_STORED_OBJECT)
			{
				if (_typeUnion._unionTypes._unknown != IntPtr.Zero)
				{
					Marshal.Release(_typeUnion._unionTypes._unknown);
				}
			}
			else if (VarType == (VarEnum)73)
			{
				VersionedStream* versionedStream = _typeUnion._unionTypes._versionedStream;
				if (versionedStream != null && versionedStream->_stream != IntPtr.Zero)
				{
					Marshal.Release(versionedStream->_stream);
				}
				Marshal.FreeCoTaskMem((nint)versionedStream);
			}
			else if (VarType == VarEnum.VT_CF)
			{
				ClipboardData* clipboardData = _typeUnion._unionTypes.clipboardData;
				if (clipboardData != null)
				{
					Marshal.FreeCoTaskMem(clipboardData->_data);
					Marshal.FreeCoTaskMem((nint)clipboardData);
				}
			}
			else if (VarType.HasFlag(VarEnum.VT_VECTOR))
			{
				switch (VarType & (VarEnum)(-4097))
				{
				case VarEnum.VT_BSTR:
				{
					Span<nint> span2 = GetRawDataRef<Vector<nint>>().AsSpan();
					for (int i = 0; i < span2.Length; i++)
					{
						Marshal.FreeBSTR(span2[i]);
					}
					break;
				}
				case VarEnum.VT_LPSTR:
				case VarEnum.VT_LPWSTR:
				{
					Span<nint> span2 = GetRawDataRef<Vector<nint>>().AsSpan();
					for (int i = 0; i < span2.Length; i++)
					{
						Marshal.FreeCoTaskMem(span2[i]);
					}
					break;
				}
				case VarEnum.VT_CF:
				{
					Span<ClipboardData> span3 = GetRawDataRef<Vector<ClipboardData>>().AsSpan();
					for (int i = 0; i < span3.Length; i++)
					{
						Marshal.FreeCoTaskMem(span3[i]._data);
					}
					break;
				}
				case VarEnum.VT_VARIANT:
				{
					Span<ComVariant> span = GetRawDataRef<Vector<ComVariant>>().AsSpan();
					for (int i = 0; i < span.Length; i++)
					{
						ComVariant comVariant = span[i];
						comVariant.Dispose();
					}
					break;
				}
				}
				Marshal.FreeCoTaskMem((nint)GetRawDataRef<Vector<byte>>()._data);
			}
		}
		this = default;
	}

	public static ComVariant Create<T>([DisallowNull] T value)
	{
		Unsafe.SkipInit<ComVariant>(out var value2);
		if (typeof(T) == typeof(DBNull))
		{
			return Null;
		}
		if (typeof(T) == typeof(short))
		{
			value2.VarType = VarEnum.VT_I2;
			value2._typeUnion._unionTypes._i2 = (short)(object)value;
		}
		else if (typeof(T) == typeof(int))
		{
			value2.VarType = VarEnum.VT_I4;
			value2._typeUnion._unionTypes._i4 = (int)(object)value;
		}
		else if (typeof(T) == typeof(float))
		{
			value2.VarType = VarEnum.VT_R4;
			value2._typeUnion._unionTypes._r4 = (float)(object)value;
		}
		else if (typeof(T) == typeof(double))
		{
			value2.VarType = VarEnum.VT_R8;
			value2._typeUnion._unionTypes._r8 = (double)(object)value;
		}
		else if (typeof(T) == typeof(CurrencyWrapper))
		{
			value2.VarType = VarEnum.VT_CY;
			value2._typeUnion._unionTypes._cy = decimal.ToOACurrency(((CurrencyWrapper)(object)value).WrappedObject);
		}
		else if (typeof(T) == typeof(DateTime))
		{
			value2.VarType = VarEnum.VT_DATE;
			value2._typeUnion._unionTypes._date = ((DateTime)(object)value).ToOADate();
		}
		else if (typeof(T) == typeof(BStrWrapper))
		{
			value2.VarType = VarEnum.VT_BSTR;
			value2._typeUnion._unionTypes._bstr = Marshal.StringToBSTR(((BStrWrapper)(object)value).WrappedObject);
		}
		else if (typeof(T) == typeof(string))
		{
			value2.VarType = VarEnum.VT_BSTR;
			value2._typeUnion._unionTypes._bstr = Marshal.StringToBSTR((string)(object)value);
		}
		else if (typeof(T) == typeof(ErrorWrapper))
		{
			value2.VarType = VarEnum.VT_ERROR;
			value2._typeUnion._unionTypes._error = ((ErrorWrapper)(object)value).ErrorCode;
		}
		else if (typeof(T) == typeof(bool))
		{
			value2.VarType = VarEnum.VT_BOOL;
			value2._typeUnion._unionTypes._bool = (short)(((bool)(object)value) ? (-1) : 0);
		}
		else if (typeof(T) == typeof(decimal))
		{
			value2._decimal = (decimal)(object)value;
			value2.VarType = VarEnum.VT_DECIMAL;
		}
		else if (typeof(T) == typeof(sbyte))
		{
			value2.VarType = VarEnum.VT_I1;
			value2._typeUnion._unionTypes._i1 = (sbyte)(object)value;
		}
		else if (typeof(T) == typeof(byte))
		{
			value2.VarType = VarEnum.VT_UI1;
			value2._typeUnion._unionTypes._ui1 = (byte)(object)value;
		}
		else if (typeof(T) == typeof(ushort))
		{
			value2.VarType = VarEnum.VT_UI2;
			value2._typeUnion._unionTypes._ui2 = (ushort)(object)value;
		}
		else if (typeof(T) == typeof(uint))
		{
			value2.VarType = VarEnum.VT_UI4;
			value2._typeUnion._unionTypes._ui4 = (uint)(object)value;
		}
		else if (typeof(T) == typeof(long))
		{
			value2.VarType = VarEnum.VT_I8;
			value2._typeUnion._unionTypes._i8 = (long)(object)value;
		}
		else
		{
			if (!(typeof(T) == typeof(ulong)))
			{
				throw new ArgumentException(SR.UnsupportedType, "T");
			}
			value2.VarType = VarEnum.VT_UI8;
			value2._typeUnion._unionTypes._ui8 = (ulong)(object)value;
		}
		return value2;
	}

	public unsafe static ComVariant CreateRaw<T>(VarEnum vt, T rawValue) where T : unmanaged
	{
		ArgumentOutOfRangeException.ThrowIfGreaterThan(sizeof(T), sizeof(UnionTypes), "T");
		switch (vt)
		{
		case VarEnum.VT_DECIMAL:
			throw new ArgumentException(SR.ComVariant_VT_DECIMAL_NotSupported_CreateRaw, "vt");
		case VarEnum.VT_VARIANT:
			throw new ArgumentException(SR.ComVariant_VT_VARIANT_In_Variant, "vt");
		default:
		{
			if (vt.HasFlag(VarEnum.VT_ARRAY))
			{
				_ = 0;
				throw new PlatformNotSupportedException(SR.ComVariant_SafeArray_PlatformNotSupported);
			}
			Unsafe.SkipInit<ComVariant>(out var value);
			value.VarType = vt;
			ref T rawDataRef = ref value.GetRawDataRef<T>();
			(VarEnum, int) tuple = (vt, sizeof(T));
			var (varEnum, _) = tuple;
			T val;
			int num;
			switch (varEnum)
			{
			case VarEnum.VT_I1:
			case VarEnum.VT_UI1:
				if (tuple.Item2 != 1)
				{
					goto IL_020f;
				}
				val = rawValue;
				break;
			case VarEnum.VT_I2:
			case VarEnum.VT_BOOL:
			case VarEnum.VT_UI2:
				if (tuple.Item2 != 2)
				{
					goto IL_020f;
				}
				val = rawValue;
				break;
			case VarEnum.VT_I4:
			case VarEnum.VT_R4:
			case VarEnum.VT_ERROR:
			case VarEnum.VT_UI4:
			case VarEnum.VT_INT:
			case VarEnum.VT_UINT:
			case VarEnum.VT_HRESULT:
				if (tuple.Item2 != 4)
				{
					goto IL_020f;
				}
				val = rawValue;
				break;
			case VarEnum.VT_R8:
			case VarEnum.VT_DATE:
			case VarEnum.VT_I8:
			case VarEnum.VT_UI8:
				if (tuple.Item2 != 8)
				{
					goto IL_020f;
				}
				val = rawValue;
				break;
			case VarEnum.VT_CY:
			case VarEnum.VT_FILETIME:
				if (tuple.Item2 != 8)
				{
					goto IL_020f;
				}
				val = rawValue;
				break;
			case VarEnum.VT_BSTR:
			case VarEnum.VT_DISPATCH:
			case VarEnum.VT_UNKNOWN:
			case VarEnum.VT_SAFEARRAY:
			case VarEnum.VT_LPSTR:
			case VarEnum.VT_LPWSTR:
			case VarEnum.VT_STREAM:
			case VarEnum.VT_STORAGE:
			case VarEnum.VT_STREAMED_OBJECT:
			case VarEnum.VT_STORED_OBJECT:
			case VarEnum.VT_CF:
			case VarEnum.VT_CLSID:
			case (VarEnum)73:
				if (sizeof(T) == 8)
				{
					val = rawValue;
					break;
				}
				goto IL_020f;
			case VarEnum.VT_RECORD:
			case (VarEnum)16420:
				if (sizeof(T) == sizeof(Record))
				{
					val = rawValue;
					break;
				}
				goto IL_020f;
			default:
				{
					num = 5;
					goto IL_0215;
				}
				IL_020f:
				num = 2;
				goto IL_0215;
				IL_0215:
				if (vt.HasFlag(VarEnum.VT_BYREF) && sizeof(T) == 8)
				{
					goto IL_0241;
				}
				if (num != 2)
				{
					if (num != 5)
					{
						goto IL_0241;
					}
					num = 6;
				}
				else
				{
					num = 3;
				}
				if (vt.HasFlag(VarEnum.VT_VECTOR) && sizeof(T) == sizeof(Vector<byte>))
				{
					goto IL_027b;
				}
				if (num != 3)
				{
					if (num != 6)
					{
						goto IL_027b;
					}
					num = 7;
				}
				else
				{
					num = 4;
				}
				if (!vt.HasFlag(VarEnum.VT_ARRAY) || sizeof(T) != 8)
				{
					if (num != 4)
					{
						if (num != 7)
						{
							goto IL_02b4;
						}
						if ((varEnum == VarEnum.VT_BLOB || varEnum == VarEnum.VT_BLOB_OBJECT) && sizeof(T) == sizeof(Blob))
						{
							val = rawValue;
							break;
						}
					}
					throw new ArgumentException(SR.Format(SR.ComVariant_SizeMustMatchVariantSize, "T", "vt"));
				}
				goto IL_02b4;
				IL_027b:
				val = rawValue;
				break;
				IL_02b4:
				val = rawValue;
				break;
				IL_0241:
				val = rawValue;
				break;
			}
			rawDataRef = val;
			return value;
		}
		}
	}

	private readonly void ThrowIfNotVarType(params VarEnum[] requiredType)
	{
		if (Array.IndexOf(requiredType, VarType) == -1)
		{
			throw new InvalidOperationException(SR.Format(SR.ComVariant_TypeIsNotSupportedType, VarType, string.Join(", ", requiredType)));
		}
	}

	public readonly T? As<T>()
	{
		if (VarType == VarEnum.VT_EMPTY)
		{
			return default;
		}
		if (typeof(T) == typeof(DBNull))
		{
			ThrowIfNotVarType(VarEnum.VT_NULL);
			return (T)(object)DBNull.Value;
		}
		if (typeof(T) == typeof(short))
		{
			ThrowIfNotVarType(VarEnum.VT_I2);
			return (T)(object)_typeUnion._unionTypes._i2;
		}
		if (typeof(T) == typeof(int))
		{
			ThrowIfNotVarType(VarEnum.VT_I4, VarEnum.VT_ERROR, VarEnum.VT_INT);
			return (T)(object)_typeUnion._unionTypes._i4;
		}
		if (typeof(T) == typeof(float))
		{
			ThrowIfNotVarType(VarEnum.VT_R4);
			return (T)(object)_typeUnion._unionTypes._r4;
		}
		if (typeof(T) == typeof(double))
		{
			ThrowIfNotVarType(VarEnum.VT_R8);
			return (T)(object)_typeUnion._unionTypes._r8;
		}
		if (typeof(T) == typeof(CurrencyWrapper))
		{
			ThrowIfNotVarType(VarEnum.VT_CY);
			return (T)(object)new CurrencyWrapper(decimal.FromOACurrency(_typeUnion._unionTypes._cy));
		}
		if (typeof(T) == typeof(DateTime))
		{
			ThrowIfNotVarType(VarEnum.VT_DATE);
			return (T)(object)DateTime.FromOADate(_typeUnion._unionTypes._date);
		}
		if (typeof(T) == typeof(BStrWrapper))
		{
			ThrowIfNotVarType(VarEnum.VT_BSTR);
			return (T)(object)new BStrWrapper(Marshal.PtrToStringBSTR(_typeUnion._unionTypes._bstr));
		}
		if (typeof(T) == typeof(string))
		{
			ThrowIfNotVarType(VarEnum.VT_BSTR);
			if (_typeUnion._unionTypes._bstr == IntPtr.Zero)
			{
				return default;
			}
			return (T)(object)Marshal.PtrToStringBSTR(_typeUnion._unionTypes._bstr);
		}
		if (typeof(T) == typeof(ErrorWrapper))
		{
			ThrowIfNotVarType(VarEnum.VT_ERROR);
			return (T)(object)new ErrorWrapper(_typeUnion._unionTypes._error);
		}
		if (typeof(T) == typeof(bool))
		{
			ThrowIfNotVarType(VarEnum.VT_BOOL);
			return (T)(object)(_typeUnion._unionTypes._bool != 0);
		}
		if (typeof(T) == typeof(decimal))
		{
			ThrowIfNotVarType(VarEnum.VT_DECIMAL);
			ComVariant comVariant = this;
			comVariant.VarType = VarEnum.VT_EMPTY;
			return (T)(object)comVariant._decimal;
		}
		if (typeof(T) == typeof(sbyte))
		{
			ThrowIfNotVarType(VarEnum.VT_I1);
			return (T)(object)_typeUnion._unionTypes._i1;
		}
		if (typeof(T) == typeof(byte))
		{
			ThrowIfNotVarType(VarEnum.VT_UI1);
			return (T)(object)_typeUnion._unionTypes._ui1;
		}
		if (typeof(T) == typeof(ushort))
		{
			ThrowIfNotVarType(VarEnum.VT_UI2);
			return (T)(object)_typeUnion._unionTypes._ui2;
		}
		if (typeof(T) == typeof(uint))
		{
			ThrowIfNotVarType(VarEnum.VT_UI4, VarEnum.VT_UINT);
			return (T)(object)_typeUnion._unionTypes._ui4;
		}
		if (typeof(T) == typeof(long))
		{
			ThrowIfNotVarType(VarEnum.VT_I8);
			return (T)(object)_typeUnion._unionTypes._i8;
		}
		if (typeof(T) == typeof(ulong))
		{
			ThrowIfNotVarType(VarEnum.VT_UI8);
			return (T)(object)_typeUnion._unionTypes._ui8;
		}
		throw new ArgumentException(SR.UnsupportedType, "T");
	}

	[UnscopedRef]
	public unsafe ref T GetRawDataRef<T>() where T : unmanaged
	{
		ArgumentOutOfRangeException.ThrowIfGreaterThan(sizeof(T), sizeof(UnionTypes), "T");
		if (typeof(T) == typeof(decimal))
		{
			throw new ArgumentException(SR.ComVariant_VT_DECIMAL_NotSupported_RawDataRef, "T");
		}
		return ref Unsafe.As<UnionTypes, T>(ref _typeUnion._unionTypes);
	}
}
