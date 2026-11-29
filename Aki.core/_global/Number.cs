using System;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;

[StructLayout(LayoutKind.Explicit)]
[JsonConverter(typeof(NumberConverter))]
[Obsolete("请尽量用明确的数值类型")]
public struct Number
{
	[FieldOffset(0)]
	private long _longValue;

	[FieldOffset(0)]
	private double _doubleValue;

	[FieldOffset(0)]
	private float _floatValue;

	[FieldOffset(8)]
	private byte _typeTag;

	private const byte IntTag = 0;

	private const byte DoubleTag = 1;

	private const byte FloatTag = 2;

	private const long TagMask = 255L;

	private static bool IsZero(Number value)
	{
		if (value.IsInt())
		{
			return value.GetInt() == 0;
		}
		if (value.IsDouble())
		{
			return Math.Abs(value.GetDouble()) < 2.2250738585072014E-308;
		}
		return Math.Abs(value.GetFloat()) < 1.1754944E-38f;
	}

	private static double GetEqualityThreshold(Number a, Number b)
	{
		if (!a.IsDouble() && !b.IsDouble())
		{
			return 1.1754943508222875E-38;
		}
		return 2.2250738585072014E-308;
	}

	private Number(long value, byte tag)
	{
		_floatValue = 0f;
		_doubleValue = 0.0;
		_longValue = value;
		_typeTag = tag;
	}

	public static Number FromInt(int value)
	{
		return new Number(value, 0);
	}

	public static Number FromDouble(double value)
	{
		Number result = new Number(0L, 1);
		result._doubleValue = value;
		return result;
	}

	public static Number FromFloat(float value)
	{
		Number result = new Number(0L, 2);
		result._floatValue = value;
		return result;
	}

	public bool IsInt()
	{
		return _typeTag == 0;
	}

	public bool IsDouble()
	{
		return _typeTag == 1;
	}

	public bool IsFloat()
	{
		return _typeTag == 2;
	}

	public bool IsNaN()
	{
		if (!IsDouble() || !double.IsNaN(_doubleValue))
		{
			if (IsFloat())
			{
				return float.IsNaN(_floatValue);
			}
			return false;
		}
		return true;
	}

	public bool IsInfinity()
	{
		if (IsDouble())
		{
			return double.IsInfinity(_doubleValue);
		}
		if (IsFloat())
		{
			return float.IsInfinity(_floatValue);
		}
		return false;
	}

	public int GetInt()
	{
		if (!IsInt())
		{
			throw new InvalidOperationException("Number is not an integer");
		}
		return (int)_longValue;
	}

	public long GetLong()
	{
		if (!IsInt())
		{
			throw new InvalidOperationException("Number is not an integer");
		}
		return _longValue;
	}

	public double GetDouble()
	{
		return _typeTag switch
		{
			1 => _doubleValue, 
			2 => _floatValue, 
			_ => _longValue, 
		};
	}

	public float GetFloat()
	{
		return _typeTag switch
		{
			2 => _floatValue, 
			1 => (float)_doubleValue, 
			_ => _longValue, 
		};
	}

	public static implicit operator Number(int value)
	{
		return FromInt(value);
	}

	public static implicit operator Number(double value)
	{
		return FromDouble(value);
	}

	public static implicit operator Number(float value)
	{
		return FromFloat(value);
	}

	public static implicit operator int(Number number)
	{
		return number.GetInt();
	}

	public static implicit operator double(Number number)
	{
		return number.GetDouble();
	}

	public static implicit operator float(Number number)
	{
		return number.GetFloat();
	}

	public static Number operator +(Number a, Number b)
	{
		if (!a.IsDouble() && !b.IsDouble())
		{
			if (!a.IsFloat() && !b.IsFloat())
			{
				return FromInt(a.GetInt() + b.GetInt());
			}
			return FromFloat(a.GetFloat() + b.GetFloat());
		}
		return FromDouble(a.GetDouble() + b.GetDouble());
	}

	public static Number operator -(Number a, Number b)
	{
		if (!a.IsDouble() && !b.IsDouble())
		{
			if (!a.IsFloat() && !b.IsFloat())
			{
				return FromInt(a.GetInt() - b.GetInt());
			}
			return FromFloat(a.GetFloat() - b.GetFloat());
		}
		return FromDouble(a.GetDouble() - b.GetDouble());
	}

	public static Number operator *(Number a, Number b)
	{
		if (!a.IsDouble() && !b.IsDouble())
		{
			if (!a.IsFloat() && !b.IsFloat())
			{
				return FromInt(a.GetInt() * b.GetInt());
			}
			return FromFloat(a.GetFloat() * b.GetFloat());
		}
		return FromDouble(a.GetDouble() * b.GetDouble());
	}

	public static Number operator /(Number a, Number b)
	{
		if (IsZero(b))
		{
			throw new DivideByZeroException("Cannot divide by zero");
		}
		if (a.IsDouble() || b.IsDouble())
		{
			return FromDouble(a.GetDouble() / b.GetDouble());
		}
		if (a.IsFloat() || b.IsFloat())
		{
			return FromFloat(a.GetFloat() / b.GetFloat());
		}
		return FromDouble(a.GetDouble() / b.GetDouble());
	}

	public static Number operator %(Number a, Number b)
	{
		if (IsZero(b))
		{
			throw new DivideByZeroException("Cannot modulo by zero");
		}
		if (a.IsDouble() || b.IsDouble())
		{
			return FromDouble(a.GetDouble() % b.GetDouble());
		}
		if (a.IsFloat() || b.IsFloat())
		{
			return FromFloat(a.GetFloat() % b.GetFloat());
		}
		return FromInt(a.GetInt() % b.GetInt());
	}

	public static Number operator ++(Number a)
	{
		if (a.IsDouble())
		{
			return FromDouble(a.GetDouble() + 1.0);
		}
		if (a.IsFloat())
		{
			return FromFloat(a.GetFloat() + 1f);
		}
		return FromInt(a.GetInt() + 1);
	}

	public static Number operator --(Number a)
	{
		if (a.IsDouble())
		{
			return FromDouble(a.GetDouble() - 1.0);
		}
		if (a.IsFloat())
		{
			return FromFloat(a.GetFloat() - 1f);
		}
		return FromInt(a.GetInt() - 1);
	}

	public static bool operator ==(Number a, Number b)
	{
		if (a.IsInt() && b.IsInt())
		{
			return a.GetInt() == b.GetInt();
		}
		return Math.Abs(a.GetDouble() - b.GetDouble()) < GetEqualityThreshold(a, b);
	}

	public static bool operator !=(Number a, Number b)
	{
		return !(a == b);
	}

	public static bool operator >(Number a, Number b)
	{
		return a.GetDouble() > b.GetDouble();
	}

	public static bool operator <=(Number a, Number b)
	{
		return a.GetDouble() <= b.GetDouble();
	}

	public static bool operator >=(Number a, Number b)
	{
		return a.GetDouble() >= b.GetDouble();
	}

	public static bool operator <(Number a, Number b)
	{
		return a.GetDouble() < b.GetDouble();
	}

	public override string ToString()
	{
		return _typeTag switch
		{
			0 => GetInt().ToString(), 
			2 => GetFloat().ToString(), 
			_ => GetDouble().ToString(), 
		};
	}
}
