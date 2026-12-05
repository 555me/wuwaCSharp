using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroCloudsActor")]
[UnrealStructLayout(1440, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1440)]
public class AKuroCloudsActor : AKuroEditorTickActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroCloudsActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroCloudsActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroCloudsActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void GetGIParams(bool bCounting, UChildActorComponent? Child01, UChildActorComponent? Child02, UMaterialParameterCollection? CloudCardCollection, FName ParameterName, float CurrentTime)
	{
		__GetGIParams_Internal(NativePtr, bCounting, Child01?.NativePtr ?? IntPtr.Zero, Child02?.NativePtr ?? IntPtr.Zero, CloudCardCollection?.NativePtr ?? IntPtr.Zero, ParameterName, CurrentTime);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetGIParams_Internal(nint @this, bool bCounting, nint Child01, nint Child02, nint CloudCardCollection, FName ParameterName, float CurrentTime);

	static AKuroCloudsActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroCloudsActor");
	}

	protected AKuroCloudsActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
