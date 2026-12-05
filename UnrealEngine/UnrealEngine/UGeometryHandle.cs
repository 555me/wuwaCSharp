using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.GeometryHandle")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class UGeometryHandle : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.GeometryHandle";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UGeometryHandle()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UGeometryHandle(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetAdditionalUV(int AdditionalUVChannel, in FVector2D UV)
	{
		__SetAdditionalUV_Internal(NativePtr, AdditionalUVChannel, in UV);
	}

	public bool IsGeometryValid()
	{
		return __IsGeometryValid_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAdditionalUV_Internal(nint @this, int AdditionalUVChannel, in FVector2D UV);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsGeometryValid_Internal(nint @this);

	static UGeometryHandle()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.GeometryHandle");
	}

	protected UGeometryHandle(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
