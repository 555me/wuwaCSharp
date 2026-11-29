using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameBudget.KuroGameBudgetBlueprintDefine")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroGameBudgetBlueprintDefine : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameBudget.KuroGameBudgetBlueprintDefine";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroGameBudgetBlueprintDefine()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroGameBudgetBlueprintDefine(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void SetGameBudgetGroupTickEnabled(UObject? WorldContextObject, EGameBudgetBlueprintGroup Group, bool bEnabled)
	{
		__SetGameBudgetGroupTickEnabled_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Group, bEnabled);
	}

	public static void Initialize(in TArray<FGameBudgetBlueprintGroupConfig>? GroupConfigs)
	{
		__Initialize_Internal((GroupConfigs ?? new TArray<FGameBudgetBlueprintGroupConfig>()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Clear();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGameBudgetGroupTickEnabled_Internal(nint WorldContextObject, EGameBudgetBlueprintGroup Group, bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Initialize_Internal(nint GroupConfigs);

	static UKuroGameBudgetBlueprintDefine()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameBudget.KuroGameBudgetBlueprintDefine");
	}

	protected UKuroGameBudgetBlueprintDefine(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
