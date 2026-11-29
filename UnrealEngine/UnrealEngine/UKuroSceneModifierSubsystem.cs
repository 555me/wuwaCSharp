using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSceneModifier.KuroSceneModifierSubsystem")]
[UnrealStructLayout(336, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 336)]
public class UKuroSceneModifierSubsystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSceneModifier.KuroSceneModifierSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroSceneModifierSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroSceneModifierSubsystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void ResetMaterialsByDataLayer(in TSet<FName>? InDataLayerLabels)
	{
		__ResetMaterialsByDataLayer_Internal(NativePtr, (InDataLayerLabels ?? new TSet<FName>()).NativeSetPtr);
	}

	public void ModifyMaterialsByDataLayer(in TSet<FName>? InDataLayerLabels, UKuroSceneMatModifyDataAsset? InMatDataAsset, bool bVisibleBeforeModify = false)
	{
		__ModifyMaterialsByDataLayer_Internal(NativePtr, (InDataLayerLabels ?? new TSet<FName>()).NativeSetPtr, InMatDataAsset?.NativePtr ?? IntPtr.Zero, bVisibleBeforeModify);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetMaterialsByDataLayer_Internal(nint @this, nint InDataLayerLabels);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ModifyMaterialsByDataLayer_Internal(nint @this, nint InDataLayerLabels, nint InMatDataAsset, bool bVisibleBeforeModify);

	static UKuroSceneModifierSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSceneModifier.KuroSceneModifierSubsystem");
	}

	protected UKuroSceneModifierSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
