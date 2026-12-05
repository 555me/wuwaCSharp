using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameBudget.KuroGameBudgetBlueprintDefine")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroGameBudgetBlueprintDefine : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetGameBudgetGroupTickEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public nint WorldContextObject;

		[FieldOffset(8)]
		public EGameBudgetBlueprintGroup Group;

		[FieldOffset(9)]
		public bool bEnabled;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __Initialize_FunctionParams
	{
		[FieldOffset(0)]
		public byte GroupConfigs;
	}

	public new const string __ObjectPath = "/Script/KuroGameBudget.KuroGameBudgetBlueprintDefine";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __SetGameBudgetGroupTickEnabled_NativeFunctionPtr;

	private static nint __Initialize_NativeFunctionPtr;

	private static nint __Clear_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe static void SetGameBudgetGroupTickEnabled(UObject? WorldContextObject, EGameBudgetBlueprintGroup Group, bool bEnabled)
	{
		__SetGameBudgetGroupTickEnabled_FunctionParams* ptr = (__SetGameBudgetGroupTickEnabled_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetGameBudgetGroupTickEnabled_NativeFunctionPtr, ptr);
		ptr->WorldContextObject = WorldContextObject?.NativePtr ?? IntPtr.Zero;
		ptr->Group = Group;
		ptr->bEnabled = bEnabled;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetGameBudgetGroupTickEnabled_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void Initialize(in TArray<FGameBudgetBlueprintGroupConfig>? GroupConfigs)
	{
		__Initialize_FunctionParams* ptr = (__Initialize_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Initialize_NativeFunctionPtr, ptr);
		TArray<FGameBudgetBlueprintGroupConfig>? obj = GroupConfigs;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->GroupConfigs));
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Initialize_NativeFunctionPtr, ptr);
		GroupConfigs?.MoveAssign((nint)(&ptr->GroupConfigs));
		UnrealReflectionUtils.DestroyStruct(__Initialize_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void Clear()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Clear_NativeFunctionPtr, null);
	}

	static UKuroGameBudgetBlueprintDefine()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameBudget.KuroGameBudgetBlueprintDefine");
	}

	protected UKuroGameBudgetBlueprintDefine(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
