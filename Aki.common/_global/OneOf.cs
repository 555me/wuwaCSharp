using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

[JsonConverter(typeof(OneOfJsonConvertor))]
public struct OneOf<T1, T2> : IEquatable<OneOf<T1, T2>>, IOneOfObject
{
	private byte _typeIndex;

	private T1 _value1;

	private T2 _value2;

	public readonly bool HasValue => _typeIndex > 0;

	public readonly bool IsT1 => _typeIndex == 1;

	public readonly bool IsT2 => _typeIndex == 2;

	public readonly T1 AsT1
	{
		get
		{
			if (!IsT1)
			{
				throw new InvalidOperationException($"Value is not {typeof(T1)}");
			}
			return _value1;
		}
	}

	public readonly T2 AsT2
	{
		get
		{
			if (!IsT2)
			{
				throw new InvalidOperationException($"Value is not {typeof(T2)}");
			}
			return _value2;
		}
	}

	public void Clear()
	{
		_typeIndex = 0;
		if (RuntimeHelpers.IsReferenceOrContainsReferences<T1>())
		{
			_value1 = default;
		}
		if (RuntimeHelpers.IsReferenceOrContainsReferences<T2>())
		{
			_value2 = default;
		}
	}

	public OneOf(T1 value)
	{
		_typeIndex = ((value != null) ? ((byte)1) : ((byte)0));
		_value1 = value;
		_value2 = default;
	}

	public OneOf(T2 value)
	{
		_typeIndex = (byte)((value != null) ? 2 : 0);
		_value2 = value;
		_value1 = default;
	}

	public static implicit operator OneOf<T1, T2>(T1 value)
	{
		return new OneOf<T1, T2>(value);
	}

	public static implicit operator OneOf<T1, T2>(T2 value)
	{
		return new OneOf<T1, T2>(value);
	}

	public static explicit operator T1(OneOf<T1, T2> oneOf)
	{
		return oneOf.AsT1;
	}

	public static explicit operator T2(OneOf<T1, T2> oneOf)
	{
		return oneOf.AsT2;
	}

	public static OneOf<T1, T2> FromT1<T>(T t1) where T : struct, T1
	{
		return new OneOf<T1, T2>((T1)(object)t1);
	}

	public static OneOf<T1, T2> FromT2<T>(T t2) where T : struct, T2
	{
		return new OneOf<T1, T2>((T2)(object)t2);
	}

	public static OneOf<T1, T2> FromT1<T>(T? t1) where T : struct, T1
	{
		if (!t1.HasValue)
		{
			return default;
		}
		return new OneOf<T1, T2>((T1)(object)t1.Value);
	}

	public static OneOf<T1, T2> FromT2<T>(T? t2) where T : struct, T2
	{
		if (!t2.HasValue)
		{
			return default;
		}
		return new OneOf<T1, T2>((T2)(object)t2.Value);
	}

	public readonly TResult Match<TResult>(Func<T1, TResult> t1, Func<T2, TResult> t2)
	{
		return _typeIndex switch
		{
			1 => t1(_value1), 
			2 => t2(_value2), 
			_ => throw new InvalidOperationException("Unexpected type index."), 
		};
	}

	public readonly object? GetValue()
	{
		return _typeIndex switch
		{
			1 => (object?)_value1, 
			2 => _value2, 
			_ => throw new InvalidOperationException("Unexpected type index."), 
		};
	}

	public readonly void Switch(Action<T1> t1, Action<T2> t2)
	{
		switch (_typeIndex)
		{
		case 1:
			t1(_value1);
			break;
		case 2:
			t2(_value2);
			break;
		default:
			throw new InvalidOperationException("Unexpected type index.");
		}
	}

	public override readonly string ToString()
	{
		switch (_typeIndex)
		{
		case 1:
		{
			T1 value2 = _value1;
			return ((value2 != null) ? value2.ToString() : null) ?? string.Empty;
		}
		case 2:
		{
			T2 value = _value2;
			return ((value != null) ? value.ToString() : null) ?? string.Empty;
		}
		default:
			return string.Empty;
		}
	}

	public readonly bool Equals(OneOf<T1, T2> other)
	{
		if (_typeIndex != other._typeIndex)
		{
			return false;
		}
		return _typeIndex switch
		{
			1 => EqualityComparer<T1>.Default.Equals(_value1, other._value1), 
			2 => EqualityComparer<T2>.Default.Equals(_value2, other._value2), 
			_ => true, 
		};
	}

	public override readonly int GetHashCode()
	{
		return _typeIndex switch
		{
			1 => EqualityComparer<T1>.Default.GetHashCode(_value1), 
			2 => EqualityComparer<T2>.Default.GetHashCode(_value2), 
			_ => 0, 
		};
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is OneOf<T1, T2> other)
		{
			return Equals(other);
		}
		return false;
	}

	public static bool operator ==(OneOf<T1, T2> left, OneOf<T1, T2> right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(OneOf<T1, T2> left, OneOf<T1, T2> right)
	{
		return !left.Equals(right);
	}
}
[JsonConverter(typeof(OneOfJsonConvertor))]
public struct OneOf<T1, T2, T3> : IEquatable<OneOf<T1, T2, T3>>, IOneOfObject
{
	private byte _typeIndex;

	private T1 _value1;

	private T2 _value2;

	private T3 _value3;

	public readonly bool HasValue => _typeIndex > 0;

	public readonly bool IsT1 => _typeIndex == 1;

	public readonly bool IsT2 => _typeIndex == 2;

	public readonly bool IsT3 => _typeIndex == 3;

	public readonly T1 AsT1
	{
		get
		{
			if (!IsT1)
			{
				throw new InvalidOperationException($"Value is not {typeof(T1)}");
			}
			return _value1;
		}
	}

	public readonly T2 AsT2
	{
		get
		{
			if (!IsT2)
			{
				throw new InvalidOperationException($"Value is not {typeof(T2)}");
			}
			return _value2;
		}
	}

	public readonly T3 AsT3
	{
		get
		{
			if (!IsT3)
			{
				throw new InvalidOperationException($"Value is not {typeof(T3)}");
			}
			return _value3;
		}
	}

	public void Clear()
	{
		_typeIndex = 0;
		if (RuntimeHelpers.IsReferenceOrContainsReferences<T1>())
		{
			_value1 = default;
		}
		if (RuntimeHelpers.IsReferenceOrContainsReferences<T2>())
		{
			_value2 = default;
		}
		if (RuntimeHelpers.IsReferenceOrContainsReferences<T3>())
		{
			_value3 = default;
		}
	}

	public OneOf(T1 value)
	{
		_typeIndex = ((value != null) ? ((byte)1) : ((byte)0));
		_value1 = value;
		_value2 = default;
		_value3 = default;
	}

	public OneOf(T2 value)
	{
		_typeIndex = (byte)((value != null) ? 2 : 0);
		_value2 = value;
		_value1 = default;
		_value3 = default;
	}

	public OneOf(T3 value)
	{
		_typeIndex = (byte)((value != null) ? 3 : 0);
		_value3 = value;
		_value1 = default;
		_value2 = default;
	}

	public static implicit operator OneOf<T1, T2, T3>(T1 value)
	{
		return new OneOf<T1, T2, T3>(value);
	}

	public static implicit operator OneOf<T1, T2, T3>(T2 value)
	{
		return new OneOf<T1, T2, T3>(value);
	}

	public static implicit operator OneOf<T1, T2, T3>(T3 value)
	{
		return new OneOf<T1, T2, T3>(value);
	}

	public static explicit operator T1(OneOf<T1, T2, T3> oneOf)
	{
		return oneOf.AsT1;
	}

	public static explicit operator T2(OneOf<T1, T2, T3> oneOf)
	{
		return oneOf.AsT2;
	}

	public static explicit operator T3(OneOf<T1, T2, T3> oneOf)
	{
		return oneOf.AsT3;
	}

	public static OneOf<T1, T2, T3> FromT1<T>(T t1) where T : struct, T1
	{
		return new OneOf<T1, T2, T3>((T1)(object)t1);
	}

	public static OneOf<T1, T2, T3> FromT2<T>(T t2) where T : struct, T2
	{
		return new OneOf<T1, T2, T3>((T2)(object)t2);
	}

	public static OneOf<T1, T2, T3> FromT3<T>(T t3) where T : struct, T3
	{
		return new OneOf<T1, T2, T3>((T3)(object)t3);
	}

	public static OneOf<T1, T2, T3> FromT1<T>(T? t1) where T : struct, T1
	{
		if (!t1.HasValue)
		{
			return default;
		}
		return new OneOf<T1, T2, T3>((T1)(object)t1.Value);
	}

	public static OneOf<T1, T2, T3> FromT2<T>(T? t2) where T : struct, T2
	{
		if (!t2.HasValue)
		{
			return default;
		}
		return new OneOf<T1, T2, T3>((T2)(object)t2.Value);
	}

	public static OneOf<T1, T2, T3> FromT3<T>(T? t3) where T : struct, T3
	{
		if (!t3.HasValue)
		{
			return default;
		}
		return new OneOf<T1, T2, T3>((T3)(object)t3.Value);
	}

	public readonly TResult Match<TResult>(Func<T1, TResult> t1, Func<T2, TResult> t2, Func<T3, TResult> t3)
	{
		return _typeIndex switch
		{
			1 => t1(_value1), 
			2 => t2(_value2), 
			3 => t3(_value3), 
			_ => throw new InvalidOperationException("Unexpected type index."), 
		};
	}

	public readonly object? GetValue()
	{
		return _typeIndex switch
		{
			1 => (object?)_value1, 
			2 => _value2, 
			3 => _value3, 
			_ => throw new InvalidOperationException("Unexpected type index."), 
		};
	}

	public readonly void Switch(Action<T1> t1, Action<T2> t2, Action<T3> t3)
	{
		switch (_typeIndex)
		{
		case 1:
			t1(_value1);
			break;
		case 2:
			t2(_value2);
			break;
		case 3:
			t3(_value3);
			break;
		default:
			throw new InvalidOperationException("Unexpected type index.");
		}
	}

	public override readonly string ToString()
	{
		switch (_typeIndex)
		{
		case 1:
		{
			T1 value2 = _value1;
			return ((value2 != null) ? value2.ToString() : null) ?? string.Empty;
		}
		case 2:
		{
			T2 value3 = _value2;
			return ((value3 != null) ? value3.ToString() : null) ?? string.Empty;
		}
		case 3:
		{
			T3 value = _value3;
			return ((value != null) ? value.ToString() : null) ?? string.Empty;
		}
		default:
			return string.Empty;
		}
	}

	public readonly bool Equals(OneOf<T1, T2, T3> other)
	{
		if (_typeIndex != other._typeIndex)
		{
			return false;
		}
		return _typeIndex switch
		{
			1 => EqualityComparer<T1>.Default.Equals(_value1, other._value1), 
			2 => EqualityComparer<T2>.Default.Equals(_value2, other._value2), 
			3 => EqualityComparer<T3>.Default.Equals(_value3, other._value3), 
			_ => true, 
		};
	}

	public override readonly int GetHashCode()
	{
		return _typeIndex switch
		{
			1 => EqualityComparer<T1>.Default.GetHashCode(_value1), 
			2 => EqualityComparer<T2>.Default.GetHashCode(_value2), 
			3 => EqualityComparer<T3>.Default.GetHashCode(_value3), 
			_ => 0, 
		};
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is OneOf<T1, T2, T3> other)
		{
			return Equals(other);
		}
		return false;
	}

	public static bool operator ==(OneOf<T1, T2, T3> left, OneOf<T1, T2, T3> right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(OneOf<T1, T2, T3> left, OneOf<T1, T2, T3> right)
	{
		return !left.Equals(right);
	}
}
[JsonConverter(typeof(OneOfJsonConvertor))]
public struct OneOf<T1, T2, T3, T4> : IEquatable<OneOf<T1, T2, T3, T4>>, IOneOfObject
{
	private byte _typeIndex;

	private T1 _value1;

	private T2 _value2;

	private T3 _value3;

	private T4 _value4;

	public readonly bool HasValue => _typeIndex > 0;

	public readonly bool IsT1 => _typeIndex == 1;

	public readonly bool IsT2 => _typeIndex == 2;

	public readonly bool IsT3 => _typeIndex == 3;

	public readonly bool IsT4 => _typeIndex == 4;

	public readonly T1 AsT1
	{
		get
		{
			if (!IsT1)
			{
				throw new InvalidOperationException($"Value is not {typeof(T1)}");
			}
			return _value1;
		}
	}

	public readonly T2 AsT2
	{
		get
		{
			if (!IsT2)
			{
				throw new InvalidOperationException($"Value is not {typeof(T2)}");
			}
			return _value2;
		}
	}

	public readonly T3 AsT3
	{
		get
		{
			if (!IsT3)
			{
				throw new InvalidOperationException($"Value is not {typeof(T3)}");
			}
			return _value3;
		}
	}

	public readonly T4 AsT4
	{
		get
		{
			if (!IsT4)
			{
				throw new InvalidOperationException($"Value is not {typeof(T4)}");
			}
			return _value4;
		}
	}

	public void Clear()
	{
		_typeIndex = 0;
		if (RuntimeHelpers.IsReferenceOrContainsReferences<T1>())
		{
			_value1 = default;
		}
		if (RuntimeHelpers.IsReferenceOrContainsReferences<T2>())
		{
			_value2 = default;
		}
		if (RuntimeHelpers.IsReferenceOrContainsReferences<T3>())
		{
			_value3 = default;
		}
		if (RuntimeHelpers.IsReferenceOrContainsReferences<T4>())
		{
			_value4 = default;
		}
	}

	public OneOf(T1 value)
	{
		_typeIndex = ((value != null) ? ((byte)1) : ((byte)0));
		_value1 = value;
		_value2 = default;
		_value3 = default;
		_value4 = default;
	}

	public OneOf(T2 value)
	{
		_typeIndex = (byte)((value != null) ? 2 : 0);
		_value2 = value;
		_value1 = default;
		_value3 = default;
		_value4 = default;
	}

	public OneOf(T3 value)
	{
		_typeIndex = (byte)((value != null) ? 3 : 0);
		_value3 = value;
		_value1 = default;
		_value2 = default;
		_value4 = default;
	}

	public OneOf(T4 value)
	{
		_typeIndex = (byte)((value != null) ? 4 : 0);
		_value4 = value;
		_value1 = default;
		_value2 = default;
		_value3 = default;
	}

	public static implicit operator OneOf<T1, T2, T3, T4>(T1 value)
	{
		return new OneOf<T1, T2, T3, T4>(value);
	}

	public static implicit operator OneOf<T1, T2, T3, T4>(T2 value)
	{
		return new OneOf<T1, T2, T3, T4>(value);
	}

	public static implicit operator OneOf<T1, T2, T3, T4>(T3 value)
	{
		return new OneOf<T1, T2, T3, T4>(value);
	}

	public static implicit operator OneOf<T1, T2, T3, T4>(T4 value)
	{
		return new OneOf<T1, T2, T3, T4>(value);
	}

	public static explicit operator T1(OneOf<T1, T2, T3, T4> oneOf)
	{
		return oneOf.AsT1;
	}

	public static explicit operator T2(OneOf<T1, T2, T3, T4> oneOf)
	{
		return oneOf.AsT2;
	}

	public static explicit operator T3(OneOf<T1, T2, T3, T4> oneOf)
	{
		return oneOf.AsT3;
	}

	public static explicit operator T4(OneOf<T1, T2, T3, T4> oneOf)
	{
		return oneOf.AsT4;
	}

	public static OneOf<T1, T2, T3, T4> FromT1<T>(T t1) where T : struct, T1
	{
		return new OneOf<T1, T2, T3, T4>((T1)(object)t1);
	}

	public static OneOf<T1, T2, T3, T4> FromT2<T>(T t2) where T : struct, T2
	{
		return new OneOf<T1, T2, T3, T4>((T2)(object)t2);
	}

	public static OneOf<T1, T2, T3, T4> FromT3<T>(T t3) where T : struct, T3
	{
		return new OneOf<T1, T2, T3, T4>((T3)(object)t3);
	}

	public static OneOf<T1, T2, T3, T4> FromT4<T>(T t4) where T : struct, T4
	{
		return new OneOf<T1, T2, T3, T4>((T4)(object)t4);
	}

	public static OneOf<T1, T2, T3, T4> FromT1<T>(T? t1) where T : struct, T1
	{
		if (!t1.HasValue)
		{
			return default;
		}
		return new OneOf<T1, T2, T3, T4>((T1)(object)t1.Value);
	}

	public static OneOf<T1, T2, T3, T4> FromT2<T>(T? t2) where T : struct, T2
	{
		if (!t2.HasValue)
		{
			return default;
		}
		return new OneOf<T1, T2, T3, T4>((T2)(object)t2.Value);
	}

	public static OneOf<T1, T2, T3, T4> FromT3<T>(T? t3) where T : struct, T3
	{
		if (!t3.HasValue)
		{
			return default;
		}
		return new OneOf<T1, T2, T3, T4>((T3)(object)t3.Value);
	}

	public static OneOf<T1, T2, T3, T4> FromT4<T>(T? t4) where T : struct, T4
	{
		if (!t4.HasValue)
		{
			return default;
		}
		return new OneOf<T1, T2, T3, T4>((T4)(object)t4.Value);
	}

	public readonly TResult Match<TResult>(Func<T1, TResult> t1, Func<T2, TResult> t2, Func<T3, TResult> t3, Func<T4, TResult> t4)
	{
		return _typeIndex switch
		{
			1 => t1(_value1), 
			2 => t2(_value2), 
			3 => t3(_value3), 
			4 => t4(_value4), 
			_ => throw new InvalidOperationException("Unexpected type index."), 
		};
	}

	public readonly object? GetValue()
	{
		return _typeIndex switch
		{
			1 => (object?)_value1, 
			2 => _value2, 
			3 => _value3, 
			4 => _value4, 
			_ => throw new InvalidOperationException("Unexpected type index."), 
		};
	}

	public readonly void Switch(Action<T1> t1, Action<T2> t2, Action<T3> t3, Action<T4> t4)
	{
		switch (_typeIndex)
		{
		case 1:
			t1(_value1);
			break;
		case 2:
			t2(_value2);
			break;
		case 3:
			t3(_value3);
			break;
		case 4:
			t4(_value4);
			break;
		default:
			throw new InvalidOperationException("Unexpected type index.");
		}
	}

	public override readonly string ToString()
	{
		switch (_typeIndex)
		{
		case 1:
		{
			T1 value2 = _value1;
			return ((value2 != null) ? value2.ToString() : null) ?? string.Empty;
		}
		case 2:
		{
			T2 value4 = _value2;
			return ((value4 != null) ? value4.ToString() : null) ?? string.Empty;
		}
		case 3:
		{
			T3 value3 = _value3;
			return ((value3 != null) ? value3.ToString() : null) ?? string.Empty;
		}
		case 4:
		{
			T4 value = _value4;
			return ((value != null) ? value.ToString() : null) ?? string.Empty;
		}
		default:
			return string.Empty;
		}
	}

	public readonly bool Equals(OneOf<T1, T2, T3, T4> other)
	{
		if (_typeIndex != other._typeIndex)
		{
			return false;
		}
		return _typeIndex switch
		{
			1 => EqualityComparer<T1>.Default.Equals(_value1, other._value1), 
			2 => EqualityComparer<T2>.Default.Equals(_value2, other._value2), 
			3 => EqualityComparer<T3>.Default.Equals(_value3, other._value3), 
			4 => EqualityComparer<T4>.Default.Equals(_value4, other._value4), 
			_ => true, 
		};
	}

	public override readonly int GetHashCode()
	{
		return _typeIndex switch
		{
			1 => EqualityComparer<T1>.Default.GetHashCode(_value1), 
			2 => EqualityComparer<T2>.Default.GetHashCode(_value2), 
			3 => EqualityComparer<T3>.Default.GetHashCode(_value3), 
			4 => EqualityComparer<T4>.Default.GetHashCode(_value4), 
			_ => 0, 
		};
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is OneOf<T1, T2, T3, T4> other)
		{
			return Equals(other);
		}
		return false;
	}

	public static bool operator ==(OneOf<T1, T2, T3, T4> left, OneOf<T1, T2, T3, T4> right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(OneOf<T1, T2, T3, T4> left, OneOf<T1, T2, T3, T4> right)
	{
		return !left.Equals(right);
	}
}
[JsonConverter(typeof(OneOfJsonConvertor))]
public struct OneOf<T1, T2, T3, T4, T5> : IEquatable<OneOf<T1, T2, T3, T4, T5>>, IOneOfObject
{
	private byte _typeIndex;

	private T1 _value1;

	private T2 _value2;

	private T3 _value3;

	private T4 _value4;

	private T5 _value5;

	public readonly bool HasValue => _typeIndex > 0;

	public readonly bool IsT1 => _typeIndex == 1;

	public readonly bool IsT2 => _typeIndex == 2;

	public readonly bool IsT3 => _typeIndex == 3;

	public readonly bool IsT4 => _typeIndex == 4;

	public readonly bool IsT5 => _typeIndex == 5;

	public readonly T1 AsT1
	{
		get
		{
			if (!IsT1)
			{
				throw new InvalidOperationException($"Value is not {typeof(T1)}");
			}
			return _value1;
		}
	}

	public readonly T2 AsT2
	{
		get
		{
			if (!IsT2)
			{
				throw new InvalidOperationException($"Value is not {typeof(T2)}");
			}
			return _value2;
		}
	}

	public readonly T3 AsT3
	{
		get
		{
			if (!IsT3)
			{
				throw new InvalidOperationException($"Value is not {typeof(T3)}");
			}
			return _value3;
		}
	}

	public readonly T4 AsT4
	{
		get
		{
			if (!IsT4)
			{
				throw new InvalidOperationException($"Value is not {typeof(T4)}");
			}
			return _value4;
		}
	}

	public readonly T5 AsT5
	{
		get
		{
			if (!IsT5)
			{
				throw new InvalidOperationException($"Value is not {typeof(T5)}");
			}
			return _value5;
		}
	}

	public void Clear()
	{
		_typeIndex = 0;
		if (RuntimeHelpers.IsReferenceOrContainsReferences<T1>())
		{
			_value1 = default;
		}
		if (RuntimeHelpers.IsReferenceOrContainsReferences<T2>())
		{
			_value2 = default;
		}
		if (RuntimeHelpers.IsReferenceOrContainsReferences<T3>())
		{
			_value3 = default;
		}
		if (RuntimeHelpers.IsReferenceOrContainsReferences<T4>())
		{
			_value4 = default;
		}
		if (RuntimeHelpers.IsReferenceOrContainsReferences<T5>())
		{
			_value5 = default;
		}
	}

	public OneOf(T1 value)
	{
		_typeIndex = ((value != null) ? ((byte)1) : ((byte)0));
		_value1 = value;
		_value2 = default;
		_value3 = default;
		_value4 = default;
		_value5 = default;
	}

	public OneOf(T2 value)
	{
		_typeIndex = (byte)((value != null) ? 2 : 0);
		_value2 = value;
		_value1 = default;
		_value3 = default;
		_value4 = default;
		_value5 = default;
	}

	public OneOf(T3 value)
	{
		_typeIndex = (byte)((value != null) ? 3 : 0);
		_value3 = value;
		_value1 = default;
		_value2 = default;
		_value4 = default;
		_value5 = default;
	}

	public OneOf(T4 value)
	{
		_typeIndex = (byte)((value != null) ? 4 : 0);
		_value4 = value;
		_value1 = default;
		_value2 = default;
		_value3 = default;
		_value5 = default;
	}

	public OneOf(T5 value)
	{
		_typeIndex = (byte)((value != null) ? 5 : 0);
		_value5 = value;
		_value1 = default;
		_value2 = default;
		_value3 = default;
		_value4 = default;
	}

	public static implicit operator OneOf<T1, T2, T3, T4, T5>(T1 value)
	{
		return new OneOf<T1, T2, T3, T4, T5>(value);
	}

	public static implicit operator OneOf<T1, T2, T3, T4, T5>(T2 value)
	{
		return new OneOf<T1, T2, T3, T4, T5>(value);
	}

	public static implicit operator OneOf<T1, T2, T3, T4, T5>(T3 value)
	{
		return new OneOf<T1, T2, T3, T4, T5>(value);
	}

	public static implicit operator OneOf<T1, T2, T3, T4, T5>(T4 value)
	{
		return new OneOf<T1, T2, T3, T4, T5>(value);
	}

	public static implicit operator OneOf<T1, T2, T3, T4, T5>(T5 value)
	{
		return new OneOf<T1, T2, T3, T4, T5>(value);
	}

	public static explicit operator T1(OneOf<T1, T2, T3, T4, T5> oneOf)
	{
		return oneOf.AsT1;
	}

	public static explicit operator T2(OneOf<T1, T2, T3, T4, T5> oneOf)
	{
		return oneOf.AsT2;
	}

	public static explicit operator T3(OneOf<T1, T2, T3, T4, T5> oneOf)
	{
		return oneOf.AsT3;
	}

	public static explicit operator T4(OneOf<T1, T2, T3, T4, T5> oneOf)
	{
		return oneOf.AsT4;
	}

	public static explicit operator T5(OneOf<T1, T2, T3, T4, T5> oneOf)
	{
		return oneOf.AsT5;
	}

	public static OneOf<T1, T2, T3, T4, T5> FromT1<T>(T t1) where T : struct, T1
	{
		return new OneOf<T1, T2, T3, T4, T5>((T1)(object)t1);
	}

	public static OneOf<T1, T2, T3, T4, T5> FromT2<T>(T t2) where T : struct, T2
	{
		return new OneOf<T1, T2, T3, T4, T5>((T2)(object)t2);
	}

	public static OneOf<T1, T2, T3, T4, T5> FromT3<T>(T t3) where T : struct, T3
	{
		return new OneOf<T1, T2, T3, T4, T5>((T3)(object)t3);
	}

	public static OneOf<T1, T2, T3, T4, T5> FromT4<T>(T t4) where T : struct, T4
	{
		return new OneOf<T1, T2, T3, T4, T5>((T4)(object)t4);
	}

	public static OneOf<T1, T2, T3, T4, T5> FromT5<T>(T t5) where T : struct, T5
	{
		return new OneOf<T1, T2, T3, T4, T5>((T5)(object)t5);
	}

	public static OneOf<T1, T2, T3, T4, T5> FromT1<T>(T? t1) where T : struct, T1
	{
		if (!t1.HasValue)
		{
			return default;
		}
		return new OneOf<T1, T2, T3, T4, T5>((T1)(object)t1.Value);
	}

	public static OneOf<T1, T2, T3, T4, T5> FromT2<T>(T? t2) where T : struct, T2
	{
		if (!t2.HasValue)
		{
			return default;
		}
		return new OneOf<T1, T2, T3, T4, T5>((T2)(object)t2.Value);
	}

	public static OneOf<T1, T2, T3, T4, T5> FromT3<T>(T? t3) where T : struct, T3
	{
		if (!t3.HasValue)
		{
			return default;
		}
		return new OneOf<T1, T2, T3, T4, T5>((T3)(object)t3.Value);
	}

	public static OneOf<T1, T2, T3, T4, T5> FromT4<T>(T? t4) where T : struct, T4
	{
		if (!t4.HasValue)
		{
			return default;
		}
		return new OneOf<T1, T2, T3, T4, T5>((T4)(object)t4.Value);
	}

	public static OneOf<T1, T2, T3, T4, T5> FromT5<T>(T? t5) where T : struct, T5
	{
		if (!t5.HasValue)
		{
			return default;
		}
		return new OneOf<T1, T2, T3, T4, T5>((T5)(object)t5.Value);
	}

	public readonly TResult Match<TResult>(Func<T1, TResult> t1, Func<T2, TResult> t2, Func<T3, TResult> t3, Func<T4, TResult> t4, Func<T5, TResult> t5)
	{
		return _typeIndex switch
		{
			1 => t1(_value1), 
			2 => t2(_value2), 
			3 => t3(_value3), 
			4 => t4(_value4), 
			5 => t5(_value5), 
			_ => throw new InvalidOperationException("Unexpected type index."), 
		};
	}

	public readonly object? GetValue()
	{
		return _typeIndex switch
		{
			1 => (object?)_value1, 
			2 => _value2, 
			3 => _value3, 
			4 => _value4, 
			5 => _value5, 
			_ => throw new InvalidOperationException("Unexpected type index."), 
		};
	}

	public readonly void Switch(Action<T1> t1, Action<T2> t2, Action<T3> t3, Action<T4> t4, Action<T5> t5)
	{
		switch (_typeIndex)
		{
		case 1:
			t1(_value1);
			break;
		case 2:
			t2(_value2);
			break;
		case 3:
			t3(_value3);
			break;
		case 4:
			t4(_value4);
			break;
		case 5:
			t5(_value5);
			break;
		default:
			throw new InvalidOperationException("Unexpected type index.");
		}
	}

	public override readonly string ToString()
	{
		switch (_typeIndex)
		{
		case 1:
		{
			T1 value3 = _value1;
			return ((value3 != null) ? value3.ToString() : null) ?? string.Empty;
		}
		case 2:
		{
			T2 value5 = _value2;
			return ((value5 != null) ? value5.ToString() : null) ?? string.Empty;
		}
		case 3:
		{
			T3 value4 = _value3;
			return ((value4 != null) ? value4.ToString() : null) ?? string.Empty;
		}
		case 4:
		{
			T4 value2 = _value4;
			return ((value2 != null) ? value2.ToString() : null) ?? string.Empty;
		}
		case 5:
		{
			T5 value = _value5;
			return ((value != null) ? value.ToString() : null) ?? string.Empty;
		}
		default:
			return string.Empty;
		}
	}

	public readonly bool Equals(OneOf<T1, T2, T3, T4, T5> other)
	{
		if (_typeIndex != other._typeIndex)
		{
			return false;
		}
		return _typeIndex switch
		{
			1 => EqualityComparer<T1>.Default.Equals(_value1, other._value1), 
			2 => EqualityComparer<T2>.Default.Equals(_value2, other._value2), 
			3 => EqualityComparer<T3>.Default.Equals(_value3, other._value3), 
			4 => EqualityComparer<T4>.Default.Equals(_value4, other._value4), 
			5 => EqualityComparer<T5>.Default.Equals(_value5, other._value5), 
			_ => true, 
		};
	}

	public override readonly int GetHashCode()
	{
		return _typeIndex switch
		{
			1 => EqualityComparer<T1>.Default.GetHashCode(_value1), 
			2 => EqualityComparer<T2>.Default.GetHashCode(_value2), 
			3 => EqualityComparer<T3>.Default.GetHashCode(_value3), 
			4 => EqualityComparer<T4>.Default.GetHashCode(_value4), 
			5 => EqualityComparer<T5>.Default.GetHashCode(_value5), 
			_ => 0, 
		};
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is OneOf<T1, T2, T3, T4, T5> other)
		{
			return Equals(other);
		}
		return false;
	}

	public static bool operator ==(OneOf<T1, T2, T3, T4, T5> left, OneOf<T1, T2, T3, T4, T5> right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(OneOf<T1, T2, T3, T4, T5> left, OneOf<T1, T2, T3, T4, T5> right)
	{
		return !left.Equals(right);
	}
}
