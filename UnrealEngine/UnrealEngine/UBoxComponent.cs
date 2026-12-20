using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.BoxComponent")]
[UnrealStructLayout(1680, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1680)]
public class UBoxComponent : UShapeComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.BoxComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BoxExtent;

	internal static int __PropertyOffset_LineThickness;

	public unsafe FVector BoxExtent
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_BoxExtent);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_BoxExtent) = value;
		}
	}

	public unsafe float LineThickness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LineThickness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LineThickness) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBoxComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBoxComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetBoxExtent(FVector InBoxExtent, bool bUpdateOverlaps = true)
	{
		__SetBoxExtent_Internal(NativePtr, InBoxExtent, bUpdateOverlaps);
	}

	public FVector GetUnscaledBoxExtent()
	{
		return __GetUnscaledBoxExtent_Internal(NativePtr);
	}

	public FVector GetScaledBoxExtent()
	{
		return __GetScaledBoxExtent_Internal(NativePtr);
	}

	public void D_SetBoxExtent(FVectorDouble InBoxExtent, bool bUpdateOverlaps = true)
	{
		__D_SetBoxExtent_Internal(NativePtr, InBoxExtent, bUpdateOverlaps);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBoxExtent_Internal(nint @this, FVector InBoxExtent, bool bUpdateOverlaps);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetUnscaledBoxExtent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetScaledBoxExtent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_SetBoxExtent_Internal(nint @this, FVectorDouble InBoxExtent, bool bUpdateOverlaps);

	static UBoxComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.BoxComponent");
	}

	protected UBoxComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
