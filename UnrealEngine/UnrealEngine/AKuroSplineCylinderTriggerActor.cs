using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroSplineCylinderTriggerActor")]
[UnrealStructLayout(1104, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1104)]
public class AKuroSplineCylinderTriggerActor : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroSplineCylinderTriggerActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MeshComponent;

	public unsafe UStaticMeshComponent? MeshComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(NativePtr + __PropertyOffset_MeshComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MeshComponent), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroSplineCylinderTriggerActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroSplineCylinderTriggerActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void GenerateMesh(USplineComponent? Spline, float CircleRadius)
	{
		__GenerateMesh_Internal(NativePtr, Spline?.NativePtr ?? IntPtr.Zero, CircleRadius);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GenerateMesh_Internal(nint @this, nint Spline, float CircleRadius);

	static AKuroSplineCylinderTriggerActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroSplineCylinderTriggerActor");
	}

	protected AKuroSplineCylinderTriggerActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
