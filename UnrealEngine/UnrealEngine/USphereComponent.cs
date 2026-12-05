using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SphereComponent")]
[UnrealStructLayout(1600, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1600)]
public class USphereComponent : UShapeComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.SphereComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SphereRadius;

	public unsafe float SphereRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SphereRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SphereRadius) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USphereComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USphereComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetSphereRadius(float InSphereRadius, bool bUpdateOverlaps = true)
	{
		__SetSphereRadius_Internal(NativePtr, InSphereRadius, bUpdateOverlaps);
	}

	public float GetUnscaledSphereRadius()
	{
		return __GetUnscaledSphereRadius_Internal(NativePtr);
	}

	public float GetShapeScale()
	{
		return __GetShapeScale_Internal(NativePtr);
	}

	public float GetScaledSphereRadius()
	{
		return __GetScaledSphereRadius_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSphereRadius_Internal(nint @this, float InSphereRadius, bool bUpdateOverlaps);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetUnscaledSphereRadius_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetShapeScale_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetScaledSphereRadius_Internal(nint @this);

	static USphereComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.SphereComponent");
	}

	protected USphereComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
