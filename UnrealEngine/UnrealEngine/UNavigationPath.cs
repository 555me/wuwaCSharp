#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/NavigationSystem.NavigationPath")]
[UnrealStructLayout(152, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 152)]
public class UNavigationPath : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/NavigationSystem.NavigationPath";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PathPoints;

	private TArray<FVector>? _PathPoints;

	public TArray<FVector> PathPoints
	{
		get
		{
			FastCheckIsValid();
			return _PathPoints ?? (_PathPoints = new TArray<FVector>(NativePtr + __PropertyOffset_PathPoints, this));
		}
		set
		{
			PathPoints.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UNavigationPath()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UNavigationPath(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public new bool IsValid()
	{
		return __IsValid_Internal(NativePtr);
	}

	public bool IsStringPulled()
	{
		return __IsStringPulled_Internal(NativePtr);
	}

	public bool IsPartial()
	{
		return __IsPartial_Internal(NativePtr);
	}

	public float GetPathLength()
	{
		return __GetPathLength_Internal(NativePtr);
	}

	public float GetPathCost()
	{
		return __GetPathCost_Internal(NativePtr);
	}

	public unsafe string GetDebugString()
	{
		return FString.ToStringAndDeleteNativePtr(__GetDebugString_Internal(NativePtr));
	}

	public void EnableDebugDrawing(bool bShouldDrawDebugData, FLinearColor? PathColor = null)
	{
		__EnableDebugDrawing_Internal(NativePtr, bShouldDrawDebugData, PathColor ?? new FLinearColor
		{
			R = 1f,
			G = 1f,
			B = 1f,
			A = 1f
		});
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsValid_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsStringPulled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPartial_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetPathLength_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetPathCost_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetDebugString_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EnableDebugDrawing_Internal(nint @this, bool bShouldDrawDebugData, FLinearColor PathColor);

	static UNavigationPath()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/NavigationSystem.NavigationPath");
	}

	protected UNavigationPath(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
