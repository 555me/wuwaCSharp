using System;

namespace CSharpScript.Utils;

public readonly struct TFormulaValue
{
	private readonly double _doubleValue;

	private readonly bool _boolValue;

	private readonly string? _stringValue;

	private readonly Entity? _entityValue;

	private readonly double[]? _doubleArrayValue;

	private readonly ContextParam? _contextValue;

	private readonly string[]? _stringArrayValue;

	private readonly TagContainer? _tagContainerValue;

	private readonly Vector? _vectorValue;

	private readonly Rotator? _rotatorValue;

	public EFormulaValueType Type { get; }

	public bool IsNull => Type == EFormulaValueType.None;

	private TFormulaValue(EFormulaValueType type, double doubleValue = 0.0, bool boolValue = false, string? stringValue = null, Entity? entityValue = null, double[]? doubleArrayValue = null, ContextParam? contextValue = null, string[]? stringArrayValue = null, TagContainer? tagContainerValue = null, Vector? vectorValue = null, Rotator? rotatorValue = null)
	{
		Type = type;
		_doubleValue = doubleValue;
		_boolValue = boolValue;
		_stringValue = stringValue;
		_entityValue = entityValue;
		_doubleArrayValue = doubleArrayValue;
		_contextValue = contextValue;
		_stringArrayValue = stringArrayValue;
		_tagContainerValue = tagContainerValue;
		_vectorValue = vectorValue;
		_rotatorValue = rotatorValue;
	}

	public static TFormulaValue FromInt(int value)
	{
		return new TFormulaValue(EFormulaValueType.Double, value);
	}

	public static TFormulaValue FromLong(long value)
	{
		return new TFormulaValue(EFormulaValueType.Double, value);
	}

	public static TFormulaValue FromFloat(float value)
	{
		return new TFormulaValue(EFormulaValueType.Double, value);
	}

	public static TFormulaValue FromDouble(double value)
	{
		return new TFormulaValue(EFormulaValueType.Double, value);
	}

	public static TFormulaValue FromBool(bool value)
	{
		return new TFormulaValue(EFormulaValueType.Bool, 0.0, value);
	}

	public static TFormulaValue FromString(string value)
	{
		return new TFormulaValue(EFormulaValueType.String, 0.0, boolValue: false, value);
	}

	public static TFormulaValue FromEntity(Entity value)
	{
		return new TFormulaValue(EFormulaValueType.Entity, 0.0, boolValue: false, null, value);
	}

	public static TFormulaValue FromIntArray(int[] value)
	{
		return new TFormulaValue(EFormulaValueType.DoubleArray, 0.0, boolValue: false, null, null, Array.ConvertAll(value, (Converter<int, double>)((int v) => v)));
	}

	public static TFormulaValue FromLongArray(long[] value)
	{
		return new TFormulaValue(EFormulaValueType.DoubleArray, 0.0, boolValue: false, null, null, Array.ConvertAll(value, (Converter<long, double>)((long v) => v)));
	}

	public static TFormulaValue FromDoubleArray(double[] value)
	{
		return new TFormulaValue(EFormulaValueType.DoubleArray, 0.0, boolValue: false, null, null, value);
	}

	public static TFormulaValue FromContext(ContextParam? value)
	{
		if (value != null)
		{
			return new TFormulaValue(EFormulaValueType.Context, 0.0, boolValue: false, null, null, null, value);
		}
		return default;
	}

	public static TFormulaValue FromStringArray(string[] value)
	{
		return new TFormulaValue(EFormulaValueType.StringArray, 0.0, boolValue: false, null, null, null, null, value);
	}

	public static TFormulaValue FromTagContainer(TagContainer value)
	{
		return new TFormulaValue(EFormulaValueType.TagContainer, 0.0, boolValue: false, null, null, null, null, null, value);
	}

	public static TFormulaValue FromVector(Vector value)
	{
		return new TFormulaValue(EFormulaValueType.Vector, 0.0, boolValue: false, null, null, null, null, null, null, value);
	}

	public static TFormulaValue FromRotator(Rotator value)
	{
		return new TFormulaValue(EFormulaValueType.Rotator, 0.0, boolValue: false, null, null, null, null, null, null, null, value);
	}

	public static TFormulaValue FromArrayLiteral(TFormulaValue[] values)
	{
		double[] array = new double[values.Length];
		bool flag = true;
		for (int i = 0; i < values.Length; i++)
		{
			if (!values[i].TryGetDouble(out var value))
			{
				flag = false;
				break;
			}
			array[i] = value;
		}
		if (flag)
		{
			return FromDoubleArray(array);
		}
		string[] array2 = new string[values.Length];
		for (int j = 0; j < values.Length; j++)
		{
			if (!values[j].TryGetString(out string value2) || value2 == null)
			{
				throw new Exception("Array literal only supports number[] or string[]");
			}
			array2[j] = value2;
		}
		return FromStringArray(array2);
	}

	public bool TryGetInt(out int value)
	{
		if (Type == EFormulaValueType.Double && _doubleValue >= -2147483648.0 && _doubleValue <= 2147483647.0)
		{
			value = (int)_doubleValue;
			return true;
		}
		value = 0;
		return false;
	}

	public bool TryGetLong(out long value)
	{
		if (Type == EFormulaValueType.Double && _doubleValue >= -9.223372036854776E+18 && _doubleValue <= 9.223372036854776E+18)
		{
			value = (long)_doubleValue;
			return true;
		}
		value = 0L;
		return false;
	}

	public bool TryGetFloat(out float value)
	{
		if (Type == EFormulaValueType.Double && _doubleValue >= -3.4028234663852886E+38 && _doubleValue <= 3.4028234663852886E+38)
		{
			value = (float)_doubleValue;
			return true;
		}
		value = 0f;
		return false;
	}

	public bool TryGetDouble(out double value)
	{
		value = _doubleValue;
		return Type == EFormulaValueType.Double;
	}

	public bool TryGetBool(out bool value)
	{
		value = _boolValue;
		return Type == EFormulaValueType.Bool;
	}

	public bool TryGetString(out string? value)
	{
		value = _stringValue;
		return Type == EFormulaValueType.String;
	}

	public bool TryGetEntity(out Entity? value)
	{
		value = _entityValue;
		return Type == EFormulaValueType.Entity;
	}

	public bool TryGetIntArray(out int[]? value)
	{
		if (Type == EFormulaValueType.DoubleArray && _doubleArrayValue != null)
		{
			value = Array.ConvertAll(_doubleArrayValue, (double element) => (int)element);
			return true;
		}
		value = null;
		return false;
	}

	public bool TryGetLongArray(out long[]? value)
	{
		if (Type == EFormulaValueType.DoubleArray && _doubleArrayValue != null)
		{
			value = Array.ConvertAll(_doubleArrayValue, (double element) => (long)element);
			return true;
		}
		value = null;
		return false;
	}

	public bool TryGetDoubleArray(out double[]? value)
	{
		value = _doubleArrayValue;
		return Type == EFormulaValueType.DoubleArray;
	}

	public bool TryGetContext(out ContextParam? value)
	{
		value = _contextValue;
		return Type == EFormulaValueType.Context;
	}

	public bool TryGetStringArray(out string[]? value)
	{
		value = _stringArrayValue;
		return Type == EFormulaValueType.StringArray;
	}

	public bool TryGetTagContainer(out TagContainer? value)
	{
		value = _tagContainerValue;
		return Type == EFormulaValueType.TagContainer;
	}

	public bool TryGetVector(out Vector? value)
	{
		value = _vectorValue;
		return Type == EFormulaValueType.Vector;
	}

	public bool TryGetRotator(out Rotator? value)
	{
		value = _rotatorValue;
		return Type == EFormulaValueType.Rotator;
	}

	public bool TryGetArrayElement(int index, out TFormulaValue value)
	{
		if (index < 0)
		{
			value = default;
			return false;
		}
		if (Type == EFormulaValueType.DoubleArray && _doubleArrayValue != null && index < _doubleArrayValue.Length)
		{
			value = FromDouble(_doubleArrayValue[index]);
			return true;
		}
		if (Type == EFormulaValueType.StringArray && _stringArrayValue != null && index < _stringArrayValue.Length)
		{
			value = FromString(_stringArrayValue[index]);
			return true;
		}
		value = default;
		return false;
	}

	public bool TryGetIndex(out int index)
	{
		if (Type == EFormulaValueType.Double && _doubleValue >= -2147483648.0 && _doubleValue <= 2147483647.0)
		{
			index = (int)_doubleValue;
			return true;
		}
		index = -1;
		return false;
	}

	private static bool IsNumeric(TFormulaValue value)
	{
		return value.Type == EFormulaValueType.Double;
	}

	public static TFormulaValue operator +(TFormulaValue operand)
	{
		if (!IsNumeric(operand))
		{
			throw new Exception($"Invalid unary + operand: {operand}");
		}
		return operand;
	}

	public static TFormulaValue operator -(TFormulaValue operand)
	{
		if (operand.Type == EFormulaValueType.Double)
		{
			return FromDouble(0.0 - operand._doubleValue);
		}
		throw new Exception($"Invalid unary - operand: {operand}");
	}

	public static TFormulaValue operator !(TFormulaValue operand)
	{
		if (!operand.TryGetBool(out var value))
		{
			throw new Exception($"Invalid unary ! operand: {operand}");
		}
		return FromBool(!value);
	}

	public static TFormulaValue operator +(TFormulaValue left, TFormulaValue right)
	{
		if (left.Type == EFormulaValueType.String || right.Type == EFormulaValueType.String)
		{
			return FromString(left.ToString() + right);
		}
		if (IsNumeric(left) && IsNumeric(right))
		{
			return FromDouble((double)left + (double)right);
		}
		throw new Exception($"Invalid operation: {left} + {right}");
	}

	public static TFormulaValue operator -(TFormulaValue left, TFormulaValue right)
	{
		if (IsNumeric(left) && IsNumeric(right))
		{
			return FromDouble((double)left - (double)right);
		}
		throw new Exception($"Invalid operation: {left} - {right}");
	}

	public static TFormulaValue operator *(TFormulaValue left, TFormulaValue right)
	{
		if (IsNumeric(left) && IsNumeric(right))
		{
			return FromDouble((double)left * (double)right);
		}
		throw new Exception($"Invalid operation: {left} * {right}");
	}

	public static TFormulaValue operator /(TFormulaValue left, TFormulaValue right)
	{
		if (IsNumeric(left) && IsNumeric(right))
		{
			return FromDouble((double)left / (double)right);
		}
		throw new Exception($"Invalid operation: {left} / {right}");
	}

	public static TFormulaValue operator %(TFormulaValue left, TFormulaValue right)
	{
		if (IsNumeric(left) && IsNumeric(right))
		{
			return FromDouble((double)left % (double)right);
		}
		throw new Exception($"Invalid operation: {left} % {right}");
	}

	public static TFormulaValue operator &(TFormulaValue left, TFormulaValue right)
	{
		if (left.TryGetBool(out var value) && right.TryGetBool(out var value2))
		{
			return FromBool(value & value2);
		}
		throw new Exception($"Invalid operation: {left} && {right}");
	}

	public static TFormulaValue operator |(TFormulaValue left, TFormulaValue right)
	{
		if (left.TryGetBool(out var value) && right.TryGetBool(out var value2))
		{
			return FromBool(value | value2);
		}
		throw new Exception($"Invalid operation: {left} || {right}");
	}

	public static bool operator >(TFormulaValue left, TFormulaValue right)
	{
		return Compare(left, right) > 0;
	}

	public static bool operator >=(TFormulaValue left, TFormulaValue right)
	{
		return Compare(left, right) >= 0;
	}

	public static bool operator <(TFormulaValue left, TFormulaValue right)
	{
		return Compare(left, right) < 0;
	}

	public static bool operator <=(TFormulaValue left, TFormulaValue right)
	{
		return Compare(left, right) <= 0;
	}

	public static bool operator ==(TFormulaValue left, TFormulaValue right)
	{
		return AreEqual(left, right);
	}

	public static bool operator !=(TFormulaValue left, TFormulaValue right)
	{
		return !AreEqual(left, right);
	}

	public override bool Equals(object? obj)
	{
		if (obj is TFormulaValue tFormulaValue)
		{
			return this == tFormulaValue;
		}
		return false;
	}

	public override int GetHashCode()
	{
		switch (Type)
		{
		case EFormulaValueType.Double:
			return HashCode.Combine(Type, _doubleValue);
		case EFormulaValueType.Bool:
			return HashCode.Combine(Type, _boolValue);
		case EFormulaValueType.String:
			return HashCode.Combine(Type, _stringValue);
		case EFormulaValueType.Entity:
			return HashCode.Combine<EFormulaValueType, Entity>(Type, _entityValue);
		case EFormulaValueType.Context:
			return HashCode.Combine(Type, _contextValue);
		case EFormulaValueType.DoubleArray:
		{
			int num2 = HashCode.Combine(Type, _doubleArrayValue?.Length ?? 0);
			if (_doubleArrayValue != null)
			{
				for (int j = 0; j < _doubleArrayValue.Length; j++)
				{
					num2 = HashCode.Combine(num2, _doubleArrayValue[j]);
				}
			}
			return num2;
		}
		case EFormulaValueType.StringArray:
		{
			int num = HashCode.Combine(Type, _stringArrayValue?.Length ?? 0);
			if (_stringArrayValue != null)
			{
				for (int i = 0; i < _stringArrayValue.Length; i++)
				{
					num = HashCode.Combine(num, _stringArrayValue[i]);
				}
			}
			return num;
		}
		case EFormulaValueType.TagContainer:
			return HashCode.Combine(Type, _tagContainerValue);
		case EFormulaValueType.Vector:
			return HashCode.Combine<EFormulaValueType, Vector>(Type, _vectorValue);
		case EFormulaValueType.Rotator:
			return HashCode.Combine<EFormulaValueType, Rotator>(Type, _rotatorValue);
		default:
			return Type.GetHashCode();
		}
	}

	private static int Compare(TFormulaValue left, TFormulaValue right)
	{
		if (IsNumeric(left) && IsNumeric(right))
		{
			double num = (double)left - (double)right;
			if (Math.Abs(num) <= double.Epsilon)
			{
				return 0;
			}
			if (!(num > 0.0))
			{
				return -1;
			}
			return 1;
		}
		throw new Exception($"Invalid compare operation: {left} and {right}");
	}

	private static bool AreEqual(TFormulaValue left, TFormulaValue right)
	{
		if (left.Type == right.Type)
		{
			switch (left.Type)
			{
			case EFormulaValueType.None:
				return true;
			case EFormulaValueType.Double:
				return Math.Abs(left._doubleValue - right._doubleValue) <= double.Epsilon;
			case EFormulaValueType.Bool:
				return left._boolValue == right._boolValue;
			case EFormulaValueType.String:
				return left._stringValue == right._stringValue;
			case EFormulaValueType.Entity:
				return left._entityValue == right._entityValue;
			case EFormulaValueType.Context:
				return left._contextValue == right._contextValue;
			case EFormulaValueType.DoubleArray:
			{
				if (left._doubleArrayValue == null || right._doubleArrayValue == null || left._doubleArrayValue.Length != right._doubleArrayValue.Length)
				{
					return false;
				}
				for (int j = 0; j < left._doubleArrayValue.Length; j++)
				{
					if (Math.Abs(left._doubleArrayValue[j] - right._doubleArrayValue[j]) > double.Epsilon)
					{
						return false;
					}
				}
				return true;
			}
			case EFormulaValueType.StringArray:
			{
				if (left._stringArrayValue == null || right._stringArrayValue == null || left._stringArrayValue.Length != right._stringArrayValue.Length)
				{
					return false;
				}
				for (int i = 0; i < left._stringArrayValue.Length; i++)
				{
					if (!string.Equals(left._stringArrayValue[i], right._stringArrayValue[i], StringComparison.Ordinal))
					{
						return false;
					}
				}
				return true;
			}
			case EFormulaValueType.TagContainer:
				return left._tagContainerValue == right._tagContainerValue;
			case EFormulaValueType.Vector:
				return object.Equals(left._vectorValue, right._vectorValue);
			case EFormulaValueType.Rotator:
				return object.Equals(left._rotatorValue, right._rotatorValue);
			default:
				return false;
			}
		}
		if (IsNumeric(left) && IsNumeric(right))
		{
			return Math.Abs((double)left - (double)right) <= double.Epsilon;
		}
		return false;
	}

	public override string ToString()
	{
		switch (Type)
		{
		case EFormulaValueType.Double:
			return _doubleValue.ToString();
		case EFormulaValueType.Bool:
			return _boolValue.ToString();
		case EFormulaValueType.String:
			return _stringValue ?? string.Empty;
		case EFormulaValueType.Entity:
			return ((object)_entityValue)?.ToString() ?? string.Empty;
		case EFormulaValueType.DoubleArray:
			if (_doubleArrayValue != null)
			{
				return "[" + string.Join(",", _doubleArrayValue) + "]";
			}
			return "[]";
		case EFormulaValueType.Context:
			return _contextValue?.ToString() ?? string.Empty;
		case EFormulaValueType.StringArray:
			if (_stringArrayValue != null)
			{
				return "[" + string.Join(",", _stringArrayValue) + "]";
			}
			return "[]";
		case EFormulaValueType.TagContainer:
			return _tagContainerValue?.ToString() ?? string.Empty;
		case EFormulaValueType.Vector:
			return ((object)_vectorValue)?.ToString() ?? string.Empty;
		case EFormulaValueType.Rotator:
			return ((object)_rotatorValue)?.ToString() ?? string.Empty;
		default:
			return string.Empty;
		}
	}

	public static implicit operator TFormulaValue(int value)
	{
		return FromInt(value);
	}

	public static implicit operator TFormulaValue(long value)
	{
		return FromLong(value);
	}

	public static implicit operator TFormulaValue(float value)
	{
		return FromFloat(value);
	}

	public static implicit operator TFormulaValue(double value)
	{
		return FromDouble(value);
	}

	public static implicit operator TFormulaValue(bool value)
	{
		return FromBool(value);
	}

	public static implicit operator TFormulaValue(string value)
	{
		return FromString(value);
	}

	public static implicit operator TFormulaValue(Entity value)
	{
		return FromEntity(value);
	}

	public static implicit operator TFormulaValue(int[] value)
	{
		return FromIntArray(value);
	}

	public static implicit operator TFormulaValue(long[] value)
	{
		return FromLongArray(value);
	}

	public static implicit operator TFormulaValue(double[] value)
	{
		return FromDoubleArray(value);
	}

	public static implicit operator TFormulaValue(string[] value)
	{
		return FromStringArray(value);
	}

	public static implicit operator TFormulaValue(ContextParam value)
	{
		return FromContext(value);
	}

	public static implicit operator TFormulaValue(TagContainer value)
	{
		return FromTagContainer(value);
	}

	public static implicit operator TFormulaValue(Vector value)
	{
		return FromVector(value);
	}

	public static implicit operator TFormulaValue(Rotator value)
	{
		return FromRotator(value);
	}

	public static implicit operator long[](TFormulaValue value)
	{
		if (!value.TryGetLongArray(out long[] value2) || value2 == null)
		{
			throw new InvalidCastException($"Cannot cast TFormulaValue(type={value.Type}) to long[].");
		}
		return value2;
	}

	public static explicit operator int(TFormulaValue value)
	{
		if (!value.TryGetInt(out var value2))
		{
			throw new InvalidCastException($"Cannot cast TFormulaValue(type={value.Type}) to int.");
		}
		return value2;
	}

	public static explicit operator long(TFormulaValue value)
	{
		if (!value.TryGetLong(out var value2))
		{
			throw new InvalidCastException($"Cannot cast TFormulaValue(type={value.Type}) to long.");
		}
		return value2;
	}

	public static explicit operator float(TFormulaValue value)
	{
		if (!value.TryGetFloat(out var value2))
		{
			throw new InvalidCastException($"Cannot cast TFormulaValue(type={value.Type}) to float.");
		}
		return value2;
	}

	public static explicit operator double(TFormulaValue value)
	{
		if (!value.TryGetDouble(out var value2))
		{
			throw new InvalidCastException($"Cannot cast TFormulaValue(type={value.Type}) to double.");
		}
		return value2;
	}

	public static explicit operator bool(TFormulaValue value)
	{
		if (!value.TryGetBool(out var value2))
		{
			throw new InvalidCastException($"Cannot cast TFormulaValue(type={value.Type}) to bool.");
		}
		return value2;
	}

	public static explicit operator string(TFormulaValue value)
	{
		if (!value.TryGetString(out string value2) || value2 == null)
		{
			throw new InvalidCastException($"Cannot cast TFormulaValue(type={value.Type}) to string.");
		}
		return value2;
	}

	public static explicit operator Entity(TFormulaValue value)
	{
		if (!value.TryGetEntity(out Entity value2) || value2 == null)
		{
			throw new InvalidCastException($"Cannot cast TFormulaValue(type={value.Type}) to Entity.");
		}
		return value2;
	}

	public static explicit operator int[](TFormulaValue value)
	{
		if (!value.TryGetIntArray(out int[] value2) || value2 == null)
		{
			throw new InvalidCastException($"Cannot cast TFormulaValue(type={value.Type}) to int[].");
		}
		return value2;
	}

	public static explicit operator double[](TFormulaValue value)
	{
		if (!value.TryGetDoubleArray(out double[] value2) || value2 == null)
		{
			throw new InvalidCastException($"Cannot cast TFormulaValue(type={value.Type}) to double[].");
		}
		return value2;
	}

	public static explicit operator string[](TFormulaValue value)
	{
		if (!value.TryGetStringArray(out string[] value2) || value2 == null)
		{
			throw new InvalidCastException($"Cannot cast TFormulaValue(type={value.Type}) to string[].");
		}
		return value2;
	}

	public static explicit operator TagContainer(TFormulaValue value)
	{
		if (!value.TryGetTagContainer(out TagContainer value2) || value2 == null)
		{
			throw new InvalidCastException($"Cannot cast TFormulaValue(type={value.Type}) to TagContainer.");
		}
		return value2;
	}

	public static explicit operator Vector(TFormulaValue value)
	{
		if (!value.TryGetVector(out Vector value2) || value2 == null)
		{
			throw new InvalidCastException($"Cannot cast TFormulaValue(type={value.Type}) to Vector.");
		}
		return value2;
	}

	public static explicit operator Rotator(TFormulaValue value)
	{
		if (!value.TryGetRotator(out Rotator value2) || value2 == null)
		{
			throw new InvalidCastException($"Cannot cast TFormulaValue(type={value.Type}) to Rotator.");
		}
		return value2;
	}
}
