using System;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.SceneItem;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsSceneInteractBlueprintFunctionLibrary.TsSceneInteractBlueprintFunctionLibrary_C")]
public class TsSceneInteractBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetSitDownState_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetEnterSitDownIndex_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetLeaveSitDownIndex_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __PreLeaveSitDownAction_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __LeaveSitDownAction_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetGiantActor_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EndCatapult_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EndBounce_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __IsAiDriver_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __IsDropItem_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __PickUpDropItem_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int targetEntityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InteractSceneItem_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int targetEntityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsSceneInteractBlueprintFunctionLibrary.TsSceneInteractBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool GetSitDownState(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterActionComponent>(entityId)?.GetSitDownState() ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetEnterSitDownIndex(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterActionComponent>(entityId)?.EnterSitDownIndex ?? 0;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetLeaveSitDownIndex(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterActionComponent>(entityId)?.LeaveSitDownIndex ?? 0;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void PreLeaveSitDownAction(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterActionComponent>(entityId)?.PreLeaveSitDownAction();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void LeaveSitDownAction(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterActionComponent>(entityId)?.LeaveSitDownAction();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static AActor? GetGiantActor(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterActionComponent>(entityId)?.Giant;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void EndCatapult(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterActionComponent>(entityId)?.EndCatapult();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void EndBounce(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterActionComponent>(entityId)?.EndBounce();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool IsAiDriver(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterAiComponent>(entityId)?.IsAiDriver ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool IsDropItem(int entityId)
	{
		return EntitySystem.Instance.GetComponent<SceneItemDropItemComponent>(entityId) != null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void PickUpDropItem(int entityId, int targetEntityId)
	{
		CreatureDataComponent component = EntitySystem.Instance.Get(targetEntityId).GetComponent<CreatureDataComponent>();
		RewardController.Instance.PickUpFightDrop(component.GetCreatureDataId(), component.GetPbDataId());
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void InteractSceneItem(int entityId, int targetEntityId)
	{
		EntitySystem.Instance.GetComponent<PawnInteractNewComponent>(targetEntityId)?.ExecuteInteractFromVision(entityId);
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsSceneInteractBlueprintFunctionLibrary.TsSceneInteractBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsSceneInteractBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsSceneInteractBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsSceneInteractBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_GetSitDownState_Implementation(__GetSitDownState_FunctionParams* __Params)
	{
		__Params->__Result = GetSitDownState(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetEnterSitDownIndex_Implementation(__GetEnterSitDownIndex_FunctionParams* __Params)
	{
		__Params->__Result = GetEnterSitDownIndex(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetLeaveSitDownIndex_Implementation(__GetLeaveSitDownIndex_FunctionParams* __Params)
	{
		__Params->__Result = GetLeaveSitDownIndex(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_PreLeaveSitDownAction_Implementation(__PreLeaveSitDownAction_FunctionParams* __Params)
	{
		PreLeaveSitDownAction(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_LeaveSitDownAction_Implementation(__LeaveSitDownAction_FunctionParams* __Params)
	{
		LeaveSitDownAction(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetGiantActor_Implementation(__GetGiantActor_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		AActor? giantActor = GetGiantActor(__Params->entityId);
		*num = ((giantActor != null) ? ((UnrealObject)giantActor).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_EndCatapult_Implementation(__EndCatapult_FunctionParams* __Params)
	{
		EndCatapult(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_EndBounce_Implementation(__EndBounce_FunctionParams* __Params)
	{
		EndBounce(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_IsAiDriver_Implementation(__IsAiDriver_FunctionParams* __Params)
	{
		__Params->__Result = IsAiDriver(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_IsDropItem_Implementation(__IsDropItem_FunctionParams* __Params)
	{
		__Params->__Result = IsDropItem(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_PickUpDropItem_Implementation(__PickUpDropItem_FunctionParams* __Params)
	{
		PickUpDropItem(__Params->entityId, __Params->targetEntityId);
	}

	protected unsafe static void __CPPCALL_InteractSceneItem_Implementation(__InteractSceneItem_FunctionParams* __Params)
	{
		InteractSceneItem(__Params->entityId, __Params->targetEntityId);
	}
}
