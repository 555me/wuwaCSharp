using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Sequential, Pack = 8)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.Interface)]
[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.Interface, PropertiesSize = 16)]
public readonly struct TScriptInterface<T> : IEqualityOperators<TScriptInterface<T>, TScriptInterface<T>, bool> where T : IUnrealInterface
{
	private readonly FScriptInterface ScriptInterface;

	public TScriptInterface(IUnrealNativeInterface? Object, int InterfaceOffset)
	{
		ScriptInterface = new FScriptInterface(Object, InterfaceOffset);
	}

	public TScriptInterface(IUnrealBlueprintInterface? Object)
	{
		ScriptInterface = new FScriptInterface(Object);
	}

	public TScriptInterface(in FScriptInterface InScriptInterface)
	{
		ScriptInterface = InScriptInterface;
	}

	public V? ToObject<V>() where V : UnrealUObject, T
	{
		return ScriptInterface.ToObject<V>();
	}

	public V? ToInterface<V>() where V : class, IUnrealInterface, T
	{
		return ScriptInterface.ToInterface<V>();
	}

	public bool Equals(TScriptInterface<T> other)
	{
		return ScriptInterface == other.ScriptInterface;
	}

	public static bool operator ==(TScriptInterface<T> left, TScriptInterface<T> right)
	{
		return left.ScriptInterface == right.ScriptInterface;
	}

	public static bool operator !=(TScriptInterface<T> left, TScriptInterface<T> right)
	{
		return !(left == right);
	}

	public override bool Equals(object? obj)
	{
		if (obj is TScriptInterface<T> other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ScriptInterface.GetHashCode();
	}

	public static implicit operator FScriptInterface(in TScriptInterface<T> A)
	{
		return A.ScriptInterface;
	}

	public static explicit operator TScriptInterface<T>(in FScriptInterface A)
	{
		return new TScriptInterface<T>(in A);
	}
}
