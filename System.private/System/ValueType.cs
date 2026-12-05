using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

[Serializable]
[TypeForwardedFrom("mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
public abstract class ValueType
{
	internal static bool DefaultEquals(object o1, object o2)
	{
		RuntimeType runtimeType = (RuntimeType)o1.GetType();
		RuntimeType runtimeType2 = (RuntimeType)o2.GetType();
		if (runtimeType != runtimeType2)
		{
			return false;
		}
		bool result = InternalEquals(o1, o2, out var fields);
		if (fields == null)
		{
			return result;
		}
		for (int i = 0; i < fields.Length; i += 2)
		{
			object obj = fields[i];
			object obj2 = fields[i + 1];
			if (obj == null)
			{
				if (obj2 != null)
				{
					return false;
				}
			}
			else if (!obj.Equals(obj2))
			{
				return false;
			}
		}
		return true;
	}

	public override bool Equals([NotNullWhen(true)] object? obj)
	{
		if (obj == null)
		{
			return false;
		}
		return DefaultEquals(this, obj);
	}

	public override int GetHashCode()
	{
		int num = InternalGetHashCode(this, out var fields);
		if (fields != null)
		{
			for (int i = 0; i < fields.Length; i++)
			{
				if (fields[i] != null)
				{
					num ^= fields[i].GetHashCode();
				}
			}
		}
		return num;
	}

	public override string? ToString()
	{
		return GetType().ToString();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int InternalGetHashCode(object o, out object[] fields);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool InternalEquals(object o1, object o2, out object[] fields);
}
