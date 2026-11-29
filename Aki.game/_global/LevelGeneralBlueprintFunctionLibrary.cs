using System;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Interaction.Struct;
using CSharpScript.Game.Module.Interaction;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/LevelGamePlay/LevelGeneralBlueprintFunctionLibrary.LevelGeneralBlueprintFunctionLibrary_C")]
public class LevelGeneralBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __UpdateEntityTag_FunctionParams
	{
		[FieldOffset(0)]
		public int inEntityId;

		[FieldOffset(8)]
		public FString inTag;

		[FieldOffset(24)]
		public bool isAdd;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 296)]
	protected ref struct __HandleConditionInteractOption_FunctionParams
	{
		[FieldOffset(0)]
		public byte inInteractOptionConfig;

		[FieldOffset(248)]
		public FString inInteractionConfigId;

		[FieldOffset(264)]
		public float inOptionIndex;

		[FieldOffset(272)]
		public nint inTrigger;

		[FieldOffset(280)]
		public nint __WorldContext;

		[FieldOffset(288)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __TriggerLevelGeneralEvents_FunctionParams
	{
		[FieldOffset(0)]
		public float inEventGroupId;

		[FieldOffset(8)]
		public nint inTrigger;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __HandleConditionalEventListen_FunctionParams
	{
		[FieldOffset(0)]
		public byte inTargetMap;

		[FieldOffset(80)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __HandleConditionPush_FunctionParams
	{
		[FieldOffset(0)]
		public int inConditionGroupId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __OpenInteractHints_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __CloseInteractHints_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/LevelGamePlay/LevelGeneralBlueprintFunctionLibrary.LevelGeneralBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void UpdateEntityTag(int inEntityId, string inTag, bool isAdd)
	{
		LevelGeneralCommons.UpdateEntityTag(inEntityId, inTag, isAdd);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool HandleConditionInteractOption(SInteractionOption inInteractOptionConfig, string inInteractionConfigId, float inOptionIndex, AActor inTrigger)
	{
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void TriggerLevelGeneralEvents(float inEventGroupId, AActor inTrigger)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void HandleConditionalEventListen(TMap<int, int> inTargetMap)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void HandleConditionPush(int inConditionGroupId)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void OpenInteractHints()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		TsInteractionUtils.OpenInteractHintView();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void CloseInteractHints()
	{
		TsInteractionUtils.CloseInteractHintView();
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/LevelGamePlay/LevelGeneralBlueprintFunctionLibrary.LevelGeneralBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public LevelGeneralBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public LevelGeneralBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected LevelGeneralBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_UpdateEntityTag_Implementation(__UpdateEntityTag_FunctionParams* __Params)
	{
		string inTag = FString.ToString((void*)(&__Params->inTag));
		UpdateEntityTag(__Params->inEntityId, inTag, __Params->isAdd);
	}

	protected unsafe static void __CPPCALL_HandleConditionInteractOption_Implementation(__HandleConditionInteractOption_FunctionParams* __Params)
	{
		SInteractionOption inInteractOptionConfig = new SInteractionOption((nint)(&__Params->inInteractOptionConfig), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		string inInteractionConfigId = FString.ToString((void*)(&__Params->inInteractionConfigId));
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->inTrigger);
		__Params->__Result = HandleConditionInteractOption(inInteractOptionConfig, inInteractionConfigId, __Params->inOptionIndex, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_TriggerLevelGeneralEvents_Implementation(__TriggerLevelGeneralEvents_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->inTrigger);
		TriggerLevelGeneralEvents(__Params->inEventGroupId, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_HandleConditionalEventListen_Implementation(__HandleConditionalEventListen_FunctionParams* __Params)
	{
		HandleConditionalEventListen(new TMap<int, int>((nint)(&__Params->inTargetMap), true, true));
	}

	protected unsafe static void __CPPCALL_HandleConditionPush_Implementation(__HandleConditionPush_FunctionParams* __Params)
	{
		HandleConditionPush(__Params->inConditionGroupId);
	}

	protected unsafe static void __CPPCALL_OpenInteractHints_Implementation(__OpenInteractHints_FunctionParams* __Params)
	{
		OpenInteractHints();
	}

	protected unsafe static void __CPPCALL_CloseInteractHints_Implementation(__CloseInteractHints_FunctionParams* __Params)
	{
		CloseInteractHints();
	}
}
