using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 8, Size = 16)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.Interface)]
[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.Interface, PropertiesSize = 16)]
public readonly struct FScriptInterface : IEquatable<FScriptInterface>, IEqualityOperators<FScriptInterface, FScriptInterface, bool>
{
	[FieldOffset(0)]
	internal readonly nint ObjectPointer;

	[FieldOffset(8)]
	internal readonly nint InterfacePointer;

	public FScriptInterface(nint InObjectPointer, nint InInterfacePointer)
	{
		ObjectPointer = InObjectPointer;
		InterfacePointer = InInterfacePointer;
	}

	public FScriptInterface(IUnrealNativeInterface? Object, int InterfaceOffset)
	{
		ObjectPointer = 0;
		InterfacePointer = 0;
		if (Object != null)
		{
			ObjectPointer = Object.NativePtr;
			InterfacePointer = ObjectPointer + InterfaceOffset;
		}
	}

	public FScriptInterface(IUnrealBlueprintInterface? Object, int InterfaceOffset = 0)
	{
		ObjectPointer = 0;
		InterfacePointer = 0;
		if (Object != null)
		{
			ObjectPointer = Object.NativePtr;
			InterfacePointer = ObjectPointer;
		}
	}

	public FScriptInterface(UnrealObject? Object, int InterfaceOffset)
	{
		ObjectPointer = 0;
		InterfacePointer = 0;
		if (Object != null)
		{
			ObjectPointer = Object.NativePtr;
			InterfacePointer = ObjectPointer;
		}
	}

	public V? ToObject<V>() where V : UnrealUObject
	{
		if (!IsValid())
		{
			return null;
		}
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<V>(ObjectPointer);
	}

	public V? ToInterface<V>() where V : class, IUnrealInterface
	{
		if (!IsValid())
		{
			return null;
		}
		return BuiltinUtils.GetOrCreateUObjectByNativePointer(ObjectPointer) as V;
	}

	public UnrealUObject? ToUObject()
	{
		if (!IsValid())
		{
			return null;
		}
		return BuiltinUtils.GetOrCreateUObjectByNativePointer(ObjectPointer);
	}

	public bool IsValid()
	{
		if (ObjectPointer != IntPtr.Zero)
		{
			return InterfacePointer != IntPtr.Zero;
		}
		return false;
	}

	public bool Equals(FScriptInterface other)
	{
		if (ObjectPointer == other.ObjectPointer)
		{
			return InterfacePointer == other.InterfacePointer;
		}
		return false;
	}

	public static bool operator ==(FScriptInterface left, FScriptInterface right)
	{
		if (left.ObjectPointer == right.ObjectPointer)
		{
			return left.InterfacePointer == right.InterfacePointer;
		}
		return false;
	}

	public static bool operator !=(FScriptInterface left, FScriptInterface right)
	{
		return !(left == right);
	}

	public override bool Equals(object? obj)
	{
		if (obj is FScriptInterface other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(ObjectPointer, InterfacePointer);
	}
}
