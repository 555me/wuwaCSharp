using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.World.Define;
using CSharpScript.Game.World.GameBudget;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/World/GameBudget/TsGameBudgetFunctionLibrary.TsGameBudgetFunctionLibrary_C")]
public class TsGameBudgetFunctionLibrary : UBlueprintFunctionLibrary, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __RegisterGameBudget_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public bool isCollisionPlant;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __UnregisterGameBudget_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	private static Dictionary<AActor, TsBlueprintGameBudgetObject> TsGameBudgetObjectMap;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/World/GameBudget/TsGameBudgetFunctionLibrary.TsGameBudgetFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	static TsGameBudgetFunctionLibrary()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void RegisterGameBudget(AActor actor, bool isCollisionPlant)
	{
		TsBlueprintGameBudgetObject tsBlueprintGameBudgetObject = new TsBlueprintGameBudgetObject(actor);
		if (tsBlueprintGameBudgetObject.HasScheduledTickMethod())
		{
			TsGameBudgetGroupConfigCache groupConfig = ((!isCollisionPlant) ? GameBudgetAllocatorConfigCreator.Instance.TsNormalEntityGroupConfig : GameBudgetAllocatorConfigCreator.Instance.TsCollisionPlantConfig);
			if (tsBlueprintGameBudgetObject.RegisterTick(groupConfig) != 0)
			{
				TsGameBudgetObjectMap[actor] = tsBlueprintGameBudgetObject;
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void UnregisterGameBudget(AActor actor)
	{
		if (TsGameBudgetObjectMap.TryGetValue(actor, out TsBlueprintGameBudgetObject value))
		{
			value.UnregisterTick();
			TsGameBudgetObjectMap.Remove(actor);
		}
	}

	public static void CreateStaticDefaultValue()
	{
		TsGameBudgetObjectMap = new Dictionary<AActor, TsBlueprintGameBudgetObject>();
	}

	public static void ResetStaticDefaultValue()
	{
		TsGameBudgetObjectMap = null;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/World/GameBudget/TsGameBudgetFunctionLibrary.TsGameBudgetFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsGameBudgetFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsGameBudgetFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsGameBudgetFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_RegisterGameBudget_Implementation(__RegisterGameBudget_FunctionParams* __Params)
	{
		RegisterGameBudget(BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor), __Params->isCollisionPlant);
	}

	protected unsafe static void __CPPCALL_UnregisterGameBudget_Implementation(__UnregisterGameBudget_FunctionParams* __Params)
	{
		UnregisterGameBudget(BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor));
	}
}
