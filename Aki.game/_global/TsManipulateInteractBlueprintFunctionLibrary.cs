using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Gameplay.MechascoutDrag;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsManipulateInteractBlueprintFunctionLibrary.TsManipulateInteractBlueprintFunctionLibrary_C")]
public class TsManipulateInteractBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetMechascoutDragInteractType_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __StartMechascoutDragInteract_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __AttachMechascoutInteractActorToSocket_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __DetachMechascoutInteractActor_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __AttachMechascoutManipulateActorToSocket_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __DetachMechascoutManipulateActor_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EndMechascoutDragInteract_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public byte dragType;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EMechascoutDragType, int> SkillIdMap = new Dictionary<EMechascoutDragType, int>
	{
		{
			EMechascoutDragType.Instant,
			5045003
		},
		{
			EMechascoutDragType.LongPress,
			5045004
		}
	};

	[StaticVariableRuleIgnore]
	private static readonly Nullable MechascoutAttachSocket = FNameUtil.GetDynamicFName("WeaponProp04");

	[StaticVariableRuleIgnore]
	private static readonly Nullable MechascoutManipulateAttachSocket = FNameUtil.GetDynamicFName("WeaponProp05");

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsManipulateInteractBlueprintFunctionLibrary.TsManipulateInteractBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static CharacterManipulateInteractComponent? GetManipulateInteractComp(int entityId)
	{
		CharacterManipulateInteractComponent component = EntitySystem.Instance.GetComponent<CharacterManipulateInteractComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return null;
		}
		return component;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static EMechascoutDragType GetMechascoutDragInteractType(int entityId)
	{
		CharacterManipulateInteractComponent manipulateInteractComp = GetManipulateInteractComp(entityId);
		if (manipulateInteractComp == null)
		{
			return EMechascoutDragType.EMechascoutDragType_MAX;
		}
		return (manipulateInteractComp.SelectedTargetInternal ?? manipulateInteractComp.BestTargetInternal)?.GetUeDragType() ?? EMechascoutDragType.EMechascoutDragType_MAX;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool StartMechascoutDragInteract(int entityId)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		CharacterManipulateInteractComponent manipulateInteractComp = GetManipulateInteractComp(entityId);
		if (manipulateInteractComp == null)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "[StartMechascoutDragInteract] 组件无效", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		SceneItemExploreInteractComponent getCurrentTarget = manipulateInteractComp.GetCurrentTarget;
		if (getCurrentTarget == null || (int)getCurrentTarget.Type.GetValueOrDefault() != 8)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "[StartMechascoutDragInteract] 无有效交互点", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		EMechascoutDragType dragType = getCurrentTarget.GetUeDragType();
		if (dragType == EMechascoutDragType.EMechascoutDragType_MAX)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "[StartMechascoutDragInteract] 无效拉拽类型", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		CharacterActorComponent component = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		Vector val = getCurrentTarget.FindNearestTriggerPoint(component.ActorLocationProxy);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "[StartMechascoutDragInteract] 未找到有效触发点", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		CharacterCustomActionComponent customActionComp = EntitySystem.Instance.GetComponent<CharacterCustomActionComponent>(entityId);
		CharacterCustomActionComponent characterCustomActionComponent = customActionComp;
		if (characterCustomActionComponent == null || !((EntityComponent)characterCustomActionComponent).Valid)
		{
			return false;
		}
		CharacterUnifiedStateComponent unifiedStateComp = EntitySystem.Instance.GetComponent<CharacterUnifiedStateComponent>(entityId);
		CharacterUnifiedStateComponent characterUnifiedStateComponent = unifiedStateComp;
		if (characterUnifiedStateComponent == null || !((EntityComponent)characterUnifiedStateComponent).Valid)
		{
			return false;
		}
		manipulateInteractComp.StartMechascoutDragInteract();
		BattleInputModel.Instance.SetAllInputEnable(enable: false, EBattleInputReason.MechascoutDrag);
		BaseActorComponent interactActorComp = ((EntityComponent)getCurrentTarget).Entity.GetComponent<BaseActorComponent>();
		Vector val2 = Vector.Create((IVector)(object)val);
		val2.Z += (double)component.ScaledHalfHeight;
		customActionComp.AddCustomMoveToLocation(val2, () =>
		{
			BaseActorComponent baseActorComponent = interactActorComp;
			if (baseActorComponent == null || !((EntityComponent)baseActorComponent).Valid)
			{
				unifiedStateComp.SetMoveState(ECharMoveState.WalkStop);
				BattleInputModel.Instance.SetAllInputEnable(enable: true, EBattleInputReason.MechascoutDrag);
				TryBeginDragSkill(entityId, dragType);
			}
			else
			{
				customActionComp.AddCustomSetTurnToTarget(interactActorComp, 0.0, ECustomSetRotationType.FaceToTarget, () =>
				{
					unifiedStateComp.SetMoveState(ECharMoveState.WalkStop);
					BattleInputModel.Instance.SetAllInputEnable(enable: true, EBattleInputReason.MechascoutDrag);
					TryBeginDragSkill(entityId, dragType);
				});
			}
		});
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool AttachMechascoutInteractActorToSocket(int entityId)
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		CharacterManipulateInteractComponent manipulateInteractComp = GetManipulateInteractComp(entityId);
		if (manipulateInteractComp == null)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "[AttachMechascoutInteractActorToSocket] 组件无效", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		SceneItemExploreInteractComponent sceneItemExploreInteractComponent = manipulateInteractComp.SelectedTargetInternal ?? manipulateInteractComp.BestTargetInternal;
		if (sceneItemExploreInteractComponent == null || !((EntityComponent)sceneItemExploreInteractComponent).Valid)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "[AttachMechascoutInteractActorToSocket] 无有效交互点", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		CharacterActorComponent component = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			TsBaseCharacter actor = component.Actor;
			if (((actor != null) ? ((ACharacter)actor).Mesh : null) != null)
			{
				AActor val = ((EntityComponent)sceneItemExploreInteractComponent).Entity.GetComponent<BaseActorComponent>()?.Owner;
				if (val == null || !((UnrealObject)val).IsValid())
				{
					Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "[AttachMechascoutInteractActorToSocket] 目标Actor无效", default(ReadOnlySpan<(string, object)>));
					return false;
				}
				val.K2_AttachToComponent((USceneComponent)(object)((ACharacter)component.Actor).Mesh, MechascoutAttachSocket.Value, (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, false, true);
				sceneItemExploreInteractComponent.SaveAndDisableActorCollision();
				return true;
			}
		}
		Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "[AttachMechascoutInteractActorToSocket] 角色Mesh无效", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool DetachMechascoutInteractActor(int entityId)
	{
		CharacterManipulateInteractComponent manipulateInteractComp = GetManipulateInteractComp(entityId);
		if (manipulateInteractComp == null)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "[DetachMechascoutInteractActor] 组件无效", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		SceneItemExploreInteractComponent sceneItemExploreInteractComponent = manipulateInteractComp.SelectedTargetInternal ?? manipulateInteractComp.BestTargetInternal;
		if (sceneItemExploreInteractComponent == null || !((EntityComponent)sceneItemExploreInteractComponent).Valid)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "[DetachMechascoutInteractActor] 无有效交互点", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		AActor val = ((EntityComponent)sceneItemExploreInteractComponent).Entity.GetComponent<BaseActorComponent>()?.Owner;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "[DetachMechascoutInteractActor] 目标Actor无效", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		val.K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
		sceneItemExploreInteractComponent.RestoreActorCollision();
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool AttachMechascoutManipulateActorToSocket(int entityId)
	{
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		CharacterManipulateComponent component = EntitySystem.Instance.GetComponent<CharacterManipulateComponent>(entityId);
		if (component == null)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "[AttachMechascoutManipulateActorToSocket] 组件无效", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Entity holdingEntity = component.GetHoldingEntity();
		if (holdingEntity == null || !((ObjectBase)holdingEntity).Valid)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "[AttachMechascoutManipulateActorToSocket] 无有效交互点", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		SceneItemManipulatableComponent component2 = holdingEntity.GetComponent<SceneItemManipulatableComponent>();
		if (component2 == null || !((EntityComponent)component2).Valid)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "[AttachMechascoutManipulateActorToSocket] 控物组件无效", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		CharacterActorComponent component3 = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component3 != null && ((EntityComponent)component3).Valid)
		{
			TsBaseCharacter actor = component3.Actor;
			if (((actor != null) ? ((ACharacter)actor).Mesh : null) != null)
			{
				AActor val = holdingEntity.GetComponent<BaseActorComponent>()?.Owner;
				if (val == null || !((UnrealObject)val).IsValid())
				{
					Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "[AttachMechascoutManipulateActorToSocket] 目标Actor无效", default(ReadOnlySpan<(string, object)>));
					return false;
				}
				val.K2_AttachToComponent((USceneComponent)(object)((ACharacter)component3.Actor).Mesh, MechascoutManipulateAttachSocket ?? FNameUtil.NONE, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, false, true);
				component2.SetEnableTargetLocationCalculation(enable: false);
				SceneItemActorComponent? actorComp = component2.ActorComp;
				if (actorComp != null && ((EntityComponent)actorComp).Valid)
				{
					component2.ActorComp.PhysicsMode = SceneItemActorComponent.EPhysicsMode.Kinematic;
				}
				component.MarkCastOnDetach();
				return true;
			}
		}
		Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "[AttachMechascoutManipulateActorToSocket] 角色Mesh无效", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool DetachMechascoutManipulateActor(int entityId)
	{
		CharacterManipulateComponent component = EntitySystem.Instance.GetComponent<CharacterManipulateComponent>(entityId);
		if (component == null)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "[AttachMechascoutManipulateActorToSocket] 组件无效", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Entity holdingEntity = component.GetHoldingEntity();
		if (holdingEntity == null || !((ObjectBase)holdingEntity).Valid)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "[DetachMechascoutInteractActor] 无有效交互点", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		SceneItemManipulatableComponent component2 = holdingEntity.GetComponent<SceneItemManipulatableComponent>();
		if (component2 == null || !((EntityComponent)component2).Valid)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "[DetachMechascoutManipulateActor] 控物组件无效", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		AActor val = holdingEntity.GetComponent<BaseActorComponent>()?.Owner;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "[DetachMechascoutInteractActor] 目标Actor无效", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		val.K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
		component2.SetEnableTargetLocationCalculation(enable: true);
		component.TryCastOnDetach();
		return true;
	}

	private static void TryBeginDragSkill(int entityId, EMechascoutDragType dragType)
	{
		if (SkillIdMap.TryGetValue(dragType, out var value) && value > 0)
		{
			BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
			if (component != null && ((EntityComponent)component).Valid)
			{
				component.BeginSkill(value, new SkillParam
				{
					Reason = "[StartMechascoutDragInteract]"
				});
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void EndMechascoutDragInteract(int entityId, EMechascoutDragType dragType)
	{
		CharacterManipulateInteractComponent manipulateInteractComp = GetManipulateInteractComp(entityId);
		if (manipulateInteractComp == null)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "[EndMechascoutDragInteract] 组件无效", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			manipulateInteractComp.EndMechascoutDragInteract();
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsManipulateInteractBlueprintFunctionLibrary.TsManipulateInteractBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsManipulateInteractBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsManipulateInteractBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsManipulateInteractBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_GetMechascoutDragInteractType_Implementation(__GetMechascoutDragInteractType_FunctionParams* __Params)
	{
		__Params->__Result = (byte)GetMechascoutDragInteractType(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_StartMechascoutDragInteract_Implementation(__StartMechascoutDragInteract_FunctionParams* __Params)
	{
		__Params->__Result = StartMechascoutDragInteract(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_AttachMechascoutInteractActorToSocket_Implementation(__AttachMechascoutInteractActorToSocket_FunctionParams* __Params)
	{
		__Params->__Result = AttachMechascoutInteractActorToSocket(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_DetachMechascoutInteractActor_Implementation(__DetachMechascoutInteractActor_FunctionParams* __Params)
	{
		__Params->__Result = DetachMechascoutInteractActor(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_AttachMechascoutManipulateActorToSocket_Implementation(__AttachMechascoutManipulateActorToSocket_FunctionParams* __Params)
	{
		__Params->__Result = AttachMechascoutManipulateActorToSocket(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_DetachMechascoutManipulateActor_Implementation(__DetachMechascoutManipulateActor_FunctionParams* __Params)
	{
		__Params->__Result = DetachMechascoutManipulateActor(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_EndMechascoutDragInteract_Implementation(__EndMechascoutDragInteract_FunctionParams* __Params)
	{
		EMechascoutDragType dragType = (EMechascoutDragType)__Params->dragType;
		EndMechascoutDragInteract(__Params->entityId, dragType);
	}
}
