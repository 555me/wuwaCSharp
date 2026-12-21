using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.SkillButtonUi;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsBattleUiBlueprintFunctionLibrary.TsBattleUiBlueprintFunctionLibrary_C")]
public class TsBattleUiBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetBattleScoreStr_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __IsGamePadPressCombineButton_FunctionParams
	{
		[FieldOffset(0)]
		public int dataType;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsBattleUiBlueprintFunctionLibrary.TsBattleUiBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static string GetBattleScoreStr()
	{
		string text = "";
		IReadOnlyDictionary<int, bool> readOnlyDictionary = BattleScoreModel.Instance?.GetScoreEnableMap();
		if (readOnlyDictionary == null)
		{
			return text;
		}
		foreach (KeyValuePair<int, bool> item in readOnlyDictionary)
		{
			if (item.Value)
			{
				int key = item.Key;
				int value = BattleScoreModel.Instance?.GetScore(key) ?? 0;
				int value2 = BattleScoreModel.Instance?.GetScoreLevel(key) ?? 0;
				text += $"Id:{key}, Score:{value}, Level:{value2} \n";
			}
		}
		return text;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool IsGamePadPressCombineButton(int dataType)
	{
		return SkillButtonUiModel.Instance.GetGamepadDataByType((ESkillButtonGamepadDataType)dataType)?.GetIsPressCombineButton() ?? false;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsBattleUiBlueprintFunctionLibrary.TsBattleUiBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsBattleUiBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsBattleUiBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsBattleUiBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_GetBattleScoreStr_Implementation(__GetBattleScoreStr_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetBattleScoreStr());
	}

	protected unsafe static void __CPPCALL_IsGamePadPressCombineButton_Implementation(__IsGamePadPressCombineButton_FunctionParams* __Params)
	{
		__Params->__Result = IsGamePadPressCombineButton(__Params->dataType);
	}
}
