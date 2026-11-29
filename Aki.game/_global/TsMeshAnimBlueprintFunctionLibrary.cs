using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Audio;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsMeshAnimBlueprintFunctionLibrary.TsMeshAnimBlueprintFunctionLibrary_C")]
public class TsMeshAnimBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __MainAnimInstance_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __MainAnimInstanceForVehicle_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetSightDirect_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVector __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetHeadBaseYawBuffer_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetHulu_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetBattleIdleTime_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetDisableBlink_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetIgnoreMontageBlinkCurve_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EnterBattleIdle_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __SetTransformWithModelBuffer_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(16)]
		public FTransformDouble transform;

		[FieldOffset(80)]
		public float timeLength;

		[FieldOffset(88)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetSightDirectEnable_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool v;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __HideWeaponsWhenHideBones_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool hide;

		[FieldOffset(8)]
		public FName socketName;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __ChangeWeaponHangState_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int weaponState;

		[FieldOffset(8)]
		public float lerpTime;

		[FieldOffset(16)]
		public byte sockets;

		[FieldOffset(32)]
		public byte transforms;

		[FieldOffset(48)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetCurrentWeaponHangState_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetIsCurrentWeaponHideEffectPlaying_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 104)]
	protected ref struct __ChangeWeapon_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public byte weaponSocket;

		[FieldOffset(96)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetRandomStandActionIndex_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __HideWeapon_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool hide;

		[FieldOffset(8)]
		public int index;

		[FieldOffset(12)]
		public bool hideEffect;

		[FieldOffset(13)]
		public bool useHighPriority;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __HideHulu_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool bHidden;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetDegMovementSlope_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetRoleFootStepState_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetIkMeshOffset_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float offset;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetWeaponBreachLevel_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __UpdateAnimInfoMeshAnim_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint animLogicParams;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __UpdateAnimInfoMeshAnimRoleNpc_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint animLogicParams;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __UpdateAnimInfoHoldingHandsRoleNpc_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint animLogicParams;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __UpdateAnimInfoByAbp_FunctionParams
	{
		[FieldOffset(0)]
		public nint abp;

		[FieldOffset(8)]
		public int entityId;

		[FieldOffset(12)]
		public float deltaTime;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 216)]
	protected ref struct __UpdateFootstepAudioEvent_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int roleEntityId;

		[FieldOffset(8)]
		public byte parameters;

		[FieldOffset(208)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ChangeTickOverlap_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool overlap;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __AnimTurnLog_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __IsNpcTurning_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetSightSpeedAndRatio_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float speed;

		[FieldOffset(8)]
		public float ratio;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 112)]
	protected ref struct __UpdateAndGetRotateBonesMap_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float deltaSeconds;

		[FieldOffset(8)]
		public byte outMap;

		[FieldOffset(88)]
		public FVector outOffset;

		[FieldOffset(104)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetSightDirectLimitAngles_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float horizontalAngle;

		[FieldOffset(8)]
		public float verticalDownAngle;

		[FieldOffset(12)]
		public float verticalUpAngle;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetRotateBonesToTagertDefault_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public FVector defaultTargetOffset;

		[FieldOffset(16)]
		public float lerpSpeed;

		[FieldOffset(20)]
		public float targetUpdateThreshold;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetRotateBonesToTagertWithTime_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public byte boneNames;

		[FieldOffset(24)]
		public float timeLength;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsMeshAnimBlueprintFunctionLibrary.TsMeshAnimBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static UAnimInstance? MainAnimInstance(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId)?.MainAnimInstance;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static UAnimInstance? MainAnimInstanceForVehicle(int entityId)
	{
		return EntitySystem.Instance.GetComponent<VehicleAnimationComponent>(entityId)?.MainAnimInstance;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVector GetSightDirect(int entityId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return EntitySystem.Instance.GetComponent<BaseAnimationComponent>(entityId)?.GetSightDirect() ?? FVector.ZeroVector;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetHeadBaseYawBuffer(int entityId)
	{
		return EntitySystem.Instance.GetComponent<BaseAnimationComponent>(entityId)?.GetHeadBaseYawBuffer() ?? 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static UMeshComponent? GetHulu(int entityId)
	{
		return (UMeshComponent?)(object)EntitySystem.Instance.GetComponent<CharacterWeaponComponent>(entityId)?.Hulu;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetBattleIdleTime(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId)?.BattleIdleEndTime ?? 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool GetDisableBlink(int entityId)
	{
		return EntitySystem.Instance.GetComponent<BaseAnimationComponent>(entityId)?.DisableBlink ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool GetIgnoreMontageBlinkCurve(int entityId)
	{
		return EntitySystem.Instance.GetComponent<BaseAnimationComponent>(entityId)?.IgnoreMontageBlinkCurve ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void EnterBattleIdle(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId)?.EnterBattleIdle();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetTransformWithModelBuffer(int entityId, FTransformDouble transform, float timeLength)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component != null)
		{
			component.SetTransformWithModelBuffer(transform, timeLength);
		}
		else
		{
			EntitySystem.Instance.GetComponent<VehicleAnimationComponent>(entityId)?.SetTransformWithModelBuffer(transform, timeLength);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetSightDirectEnable(int entityId, bool v)
	{
		BaseAnimationComponent component = EntitySystem.Instance.GetComponent<BaseAnimationComponent>(entityId);
		if (component != null)
		{
			component.EnableSightDirect = v;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void HideWeaponsWhenHideBones(int entityId, bool hide, FName socketName)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		EntitySystem.Instance.GetComponent<CharacterWeaponComponent>(entityId)?.HideWeaponsWhenHideBones(hide, socketName);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ChangeWeaponHangState(int entityId, int weaponState, float lerpTime, ref TArray<FName> sockets, ref TArray<FTransform> transforms)
	{
		EntitySystem.Instance.GetComponent<CharacterWeaponComponent>(entityId)?.ChangeWeaponHangState(weaponState, sockets, transforms, lerpTime, "TsMeshAnimBlueprintFunctionLibrary");
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static int GetCurrentWeaponHangState(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterWeaponComponent>(entityId)?.CurrentHangState ?? 0;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool GetIsCurrentWeaponHideEffectPlaying(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterWeaponComponent>(entityId)?.IsCurrentWeaponHideEffectPlaying() ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ChangeWeapon(int entityId, SWeaponSocketItem weaponSocket)
	{
		EntitySystem.Instance.GetComponent<CharacterWeaponComponent>(entityId)?.ChangeWeaponByWeaponSocketItem(weaponSocket);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetRandomStandActionIndex(int entityId)
	{
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null)
		{
			return 0f;
		}
		return component.GetRandomStandActionIndex();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void HideWeapon(int entityId, bool hide, int index, bool hideEffect = true, bool useHighPriority = false)
	{
		EntitySystem.Instance.GetComponent<CharacterWeaponComponent>(entityId)?.HideWeapon(index, hide, hideEffect, bNormaState: false, useHighPriority ? EWeaponExtraVisibleType.HighCustom : EWeaponExtraVisibleType.LowCustom);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void HideHulu(int entityId, bool bHidden)
	{
		EntitySystem.Instance.GetComponent<CharacterWeaponComponent>(entityId)?.SetHuluHidden(bHidden);
	}

	protected static void ChangeMeshAnim(int entityId, USkeletalMesh meshClass, TSubclassOf<UAnimInstance> animBlueprintClass)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId)?.ChangeMeshAnim(meshClass, animBlueprintClass);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetDegMovementSlope(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId)?.DegMovementSlope ?? 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetRoleFootStepState(int entityId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent component = EntitySystem.Instance.GetComponent<CreatureDataComponent>(entityId);
		if (component == null)
		{
			return "";
		}
		if ((int)component.GetEntityType() == 0)
		{
			int playerId = component.GetPlayerId();
			bool isSelf = PlayerInfoModel.Instance.GetId() == playerId;
			int roleId = component.GetRoleId();
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId, isSelf);
			if (roleDataById != null)
			{
				Nullable val = roleDataById.GetRoleConfig();
				if (val.HasValue)
				{
					RoleInfo value = val.Value;
					return value.FootStepState;
				}
			}
		}
		return "";
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetIkMeshOffset(int entityId, float offset)
	{
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component != null)
		{
			component.IkMeshOffset = offset;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetWeaponBreachLevel(int entityId)
	{
		CharacterWeaponComponent component = EntitySystem.Instance.GetComponent<CharacterWeaponComponent>(entityId);
		if (component != null)
		{
			return component.GetWeaponBreachLevel();
		}
		return -1f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void UpdateAnimInfoMeshAnim(int entityId, BP_ABPLogicParams_C animLogicParams)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
			float battleIdleEndTime = component.BattleIdleEndTime;
			if (animLogicParamsSetter.BattleIdleTime != battleIdleEndTime)
			{
				animLogicParamsSetter.BattleIdleTime = battleIdleEndTime;
				animLogicParams.BattleIdleTimeRef = battleIdleEndTime;
			}
			float degMovementSlope = component.DegMovementSlope;
			if (animLogicParamsSetter.DegMovementSlope != degMovementSlope)
			{
				animLogicParamsSetter.DegMovementSlope = degMovementSlope;
				animLogicParams.DegMovementSlopeRef = degMovementSlope;
			}
			Vector tsSightDirect = component.GetTsSightDirect();
			if (!animLogicParamsSetter.SightDirect.Equals(tsSightDirect, 9.999999747378752E-05))
			{
				animLogicParamsSetter.SightDirect.DeepCopy(tsSightDirect);
				animLogicParams.SightDirectRef = tsSightDirect.ToUeVectorOld();
			}
			bool disableBlink = component.DisableBlink;
			if (animLogicParamsSetter.DisableBlink != disableBlink)
			{
				animLogicParamsSetter.DisableBlink = disableBlink;
				animLogicParams.DisableBlinkRef = disableBlink;
			}
			bool ragRollQuitState = EntitySystem.Instance.GetComponent<CharacterPhysicsAssetComponent>(entityId).GetRagRollQuitState();
			if (animLogicParamsSetter.RagQuitState != ragRollQuitState)
			{
				animLogicParamsSetter.RagQuitState = ragRollQuitState;
				animLogicParams.RagQuitStateRef = ragRollQuitState;
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void UpdateAnimInfoMeshAnimRoleNpc(int entityId, BP_ABPLogicParams_C animLogicParams)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
			float degMovementSlope = component.DegMovementSlope;
			if (animLogicParamsSetter.DegMovementSlope != degMovementSlope)
			{
				animLogicParamsSetter.DegMovementSlope = degMovementSlope;
				animLogicParams.DegMovementSlopeRef = degMovementSlope;
			}
			Vector tsSightDirect = component.GetTsSightDirect();
			if (!animLogicParamsSetter.SightDirect.Equals(tsSightDirect, 9.999999747378752E-05))
			{
				animLogicParamsSetter.SightDirect.DeepCopy(tsSightDirect);
				animLogicParams.SightDirectRef = tsSightDirect.ToUeVectorOld();
			}
			bool disableBlink = component.DisableBlink;
			if (animLogicParamsSetter.DisableBlink != disableBlink)
			{
				animLogicParamsSetter.DisableBlink = disableBlink;
				animLogicParams.DisableBlinkRef = disableBlink;
			}
			Vector2D tsLookAt = component.GetTsLookAt();
			if (!animLogicParamsSetter.LookAt.Equals(tsLookAt, 9.999999747378752E-05))
			{
				animLogicParamsSetter.LookAt.DeepCopy(tsLookAt);
				animLogicParams.LookAtRef = tsLookAt.ToUeVector2D(false);
			}
			bool ignoreMontageBlinkCurve = component.IgnoreMontageBlinkCurve;
			if (animLogicParamsSetter.IgnoreMontageBlinkCurve != ignoreMontageBlinkCurve)
			{
				animLogicParamsSetter.IgnoreMontageBlinkCurve = ignoreMontageBlinkCurve;
				animLogicParams.IgnoreMontageBlinkCurve = ignoreMontageBlinkCurve;
			}
			if (animLogicParamsSetter.EnableBlendSpaceLookAt != component.EnableBlendSpaceLookAt)
			{
				animLogicParamsSetter.EnableBlendSpaceLookAt = component.EnableBlendSpaceLookAt;
				animLogicParams.EnableBlendSpaceLookAtRef = component.EnableBlendSpaceLookAt;
			}
			if (animLogicParamsSetter.EnableLowerBlend != component.EnableLowerBlend)
			{
				animLogicParamsSetter.EnableLowerBlend = component.EnableLowerBlend;
				animLogicParams.StateLowerBlend = component.EnableLowerBlend;
			}
			if (animLogicParamsSetter.EnableLeftArmBlend != component.EnableLeftArmBlend)
			{
				animLogicParamsSetter.EnableLeftArmBlend = component.EnableLeftArmBlend;
				animLogicParams.StateLeftArmBlend = component.EnableLeftArmBlend;
			}
			if (animLogicParamsSetter.EnableRightArmBlend != component.EnableRightArmBlend)
			{
				animLogicParamsSetter.EnableRightArmBlend = component.EnableRightArmBlend;
				animLogicParams.StateRightArmBlend = component.EnableRightArmBlend;
			}
			if (animLogicParamsSetter.DisableHumanIk != component.DisableHumanIk)
			{
				animLogicParamsSetter.DisableHumanIk = component.DisableHumanIk;
				animLogicParams.DisableHumanIkRef = component.DisableHumanIk;
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void UpdateAnimInfoHoldingHandsRoleNpc(int entityId, BP_ABPLogicParams_C animLogicParams)
	{
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		CharacterHoldingHandsComponent component2 = EntitySystem.Instance.GetComponent<CharacterHoldingHandsComponent>(entityId);
		if (component2 == null)
		{
			return;
		}
		AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
		IkTarget handIkTarget = component2.GetHandIkTarget(EHandType.Left);
		if (handIkTarget != null && !animLogicParamsSetter.LeftHandIkTarget.Equals(handIkTarget))
		{
			animLogicParamsSetter.LeftHandIkTarget.DeepCopy(handIkTarget);
			FIKTarget handIkTargetUe = component2.GetHandIkTargetUe(EHandType.Left);
			if ((UnrealScriptStructProxy)(object)handIkTargetUe != (UnrealScriptStructProxy)null)
			{
				animLogicParams.LeftHandIKTargetCS = handIkTargetUe;
			}
		}
		IkTarget handIkTarget2 = component2.GetHandIkTarget(EHandType.Right);
		if (handIkTarget2 != null && !animLogicParamsSetter.RightHandIkTarget.Equals(handIkTarget2))
		{
			animLogicParamsSetter.RightHandIkTarget.DeepCopy(handIkTarget2);
			FIKTarget handIkTargetUe2 = component2.GetHandIkTargetUe(EHandType.Right);
			if ((UnrealScriptStructProxy)(object)handIkTargetUe2 != (UnrealScriptStructProxy)null)
			{
				animLogicParams.RightHandIKTargetCS = handIkTargetUe2;
			}
		}
		bool isHoldingHands = component2.GetIsHoldingHands();
		if (isHoldingHands != animLogicParamsSetter.IsHoldingHands)
		{
			animLogicParamsSetter.IsHoldingHands = isHoldingHands;
			animLogicParams.IsHoldingHands = isHoldingHands;
		}
		bool isBeHoldingHands = component2.GetIsBeHoldingHands();
		if (isBeHoldingHands != animLogicParamsSetter.IsBeHoldingHands)
		{
			animLogicParamsSetter.IsBeHoldingHands = isBeHoldingHands;
			animLogicParams.IsBeHoldingHands = isBeHoldingHands;
		}
		bool flag = component2.GetHandReachable(EHandType.Left) || component2.GetHandReachable(EHandType.Right);
		if (flag != animLogicParamsSetter.IsHoldingHandsReachable)
		{
			animLogicParamsSetter.IsHoldingHandsReachable = flag;
			animLogicParams.IsHoldingHandsReachable = flag;
		}
		bool isAcceptingInvitation = component2.GetIsAcceptingInvitation();
		if (isAcceptingInvitation != animLogicParamsSetter.IsAcceptingInvitation)
		{
			animLogicParamsSetter.IsAcceptingInvitation = isAcceptingInvitation;
			animLogicParams.IsAcceptingInvitation = isAcceptingInvitation;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void UpdateAnimInfoByAbp(UAnimInstance abp, int entityId, float deltaTime)
	{
		AnimController.Instance.UpdateAnimInfoByAbp(abp, entityId, deltaTime);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void UpdateFootstepAudioEvent(int entityId, int roleEntityId, SFootstepAudioEventParam parameters)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		FHitResult 碰撞信息 = parameters.碰撞信息;
		if (!parameters.状态_地面_Sprint && !碰撞信息.bBlockingHit)
		{
			return;
		}
		CharacterActorComponent component = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		AActor owner = component.Owner;
		if (!(owner is TsBaseCharacter))
		{
			return;
		}
		TsBaseCharacter tsBaseCharacter = (TsBaseCharacter)(object)owner;
		EventSystem.Instance.EmitWithTarget(((EntityComponent)component).Entity, EEventName.OnCharFootOnTheGround, p1: false);
		EventSystem.Instance.Emit(EEventName.OnCharFootOnTheGround, p1: false);
		CharacterAkComponent component2 = ((EntityComponent)component).Entity.GetComponent<CharacterAkComponent>();
		if (component2 == null || !((EntityComponent)component2).Valid)
		{
			return;
		}
		UAkComponent akComponentBySocketName = component2.GetAkComponentBySocketName(FNameUtil.GetDynamicFName("hitcase").Value);
		if (akComponentBySocketName == null || !((UnrealObject)akComponentBySocketName).IsValid())
		{
			return;
		}
		FVector val;
		if (!tsBaseCharacter.CharRenderingComponent.GetInWater())
		{
			FVector_NetQuantize location = 碰撞信息.Location;
			val = FVector_NetQuantize.op_Implicit(ref location);
		}
		else
		{
			val = parameters.缓存角色位置;
		}
		FVector val2 = val;
		string text = "";
		UWorld world = GlobalData.World;
		if (tsBaseCharacter.CharRenderingComponent.GetInWater())
		{
			UAkGameplayStatics.SetRTPCValue((UAkRtpc)null, (float)component2.WaterDepth, 0, (AActor)null, FNameUtil.NONE);
			text = "WaterSurface";
		}
		else
		{
			if (world == null || !((UnrealObject)world).IsValid())
			{
				return;
			}
			FVectorDouble location2 = UKismetMathLibrary.Conv_VectorToVectorDouble(val2);
			FoliageAudioInfo foliageAudioInfo = AudioUtils.Instance.QueryFoliageAudioPhysicalMaterial(location2);
			UPhysicalMaterial val3 = (碰撞信息.PhysMaterial.IsValid(false, false) ? 碰撞信息.PhysMaterial.Get() : null);
			if (foliageAudioInfo != null && foliageAudioInfo.IsHitFoliage && foliageAudioInfo.PhysicalMaterial != null)
			{
				val3 = foliageAudioInfo.PhysicalMaterial;
			}
			Nullable val4 = ((val3 != null) ? new Nullable(val3.SurfaceType) : ((Nullable)null));
			FName val5 = (val4.HasValue ? UKuroAudioMaterialSettings.GetFootstepTextureName(TEnumAsByte<EPhysicalSurface>.op_Implicit(val4.Value)) : FNameUtil.NONE);
			text = ((val5 == FNameUtil.NONE) ? ((object)val5/*cast due to constrained. prefix*/).ToString() : "");
			text = ((text.Length > 0) ? text : CharacterFootEffectComponent.EFootstepTexture.DirtSurface.ToEnumString());
		}
		akComponentBySocketName.SetSwitch((UAkSwitchValue)null, "FootStep_Ground_Texture", text);
		component2.FootSwitch = text;
		akComponentBySocketName.SetSwitch((UAkSwitchValue)null, "FootStep_Shoes", GetRoleFootStepState(roleEntityId));
		if (parameters.状态_地面_Walk || parameters.状态_跑停_WalkStop)
		{
			UAkAudioEvent? walkAkAudioEvent = parameters.WalkAkAudioEvent;
			FOnAkPostEventCallback val6 = null;
			((UAkGameObject)akComponentBySocketName).PostAkEvent(walkAkAudioEvent, 0, ref val6, "");
		}
		else if (parameters.状态_地面_Run || parameters.状态_跑停_RunStop)
		{
			UAkAudioEvent? runAkAudioEvent = parameters.RunAkAudioEvent;
			FOnAkPostEventCallback val6 = null;
			((UAkGameObject)akComponentBySocketName).PostAkEvent(runAkAudioEvent, 0, ref val6, "");
		}
		else if (parameters.状态_地面_Sprint || parameters.状态_跑停_SprintStop)
		{
			UAkAudioEvent? sprintAkAudioEvent = parameters.SprintAkAudioEvent;
			FOnAkPostEventCallback val6 = null;
			((UAkGameObject)akComponentBySocketName).PostAkEvent(sprintAkAudioEvent, 0, ref val6, "");
		}
		else
		{
			UAkAudioEvent? fallbackAkAudioEvent = parameters.FallbackAkAudioEvent;
			FOnAkPostEventCallback val6 = null;
			((UAkGameObject)akComponentBySocketName).PostAkEvent(fallbackAkAudioEvent, 0, ref val6, "");
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ChangeTickOverlap(int entityId, bool overlap)
	{
		EntitySystem.Instance.GetComponent<UeSkeletalTickManageComponent>(entityId).SetTakeOverTick(overlap);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void AnimTurnLog(int entityId)
	{
		CharacterActorComponent component = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("EntityId", entityId);
			buffer[1] = ("CurrentFacing", component.ActorRotationProxy);
			buffer[2] = ("InputFace", component.InputRotatorProxy);
			instance.Info((ELogModule)86, (ELogAuthor)6, "AnimTurn 1058338", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool IsNpcTurning(int entityId)
	{
		return EntitySystem.Instance.GetComponent<NpcMoveComponent>(entityId)?.IsTurning ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetSightSpeedAndRatio(int entityId, float speed, float ratio)
	{
		EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId)?.SetSightSpeedAndRatio(speed, ratio);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void UpdateAndGetRotateBonesMap(int entityId, float deltaSeconds, ref TMap<string, float> outMap, ref FVector outOffset)
	{
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component != null && component.RotateBonesToTargetMgr != null)
		{
			component.RotateBonesToTargetMgr.Update(deltaSeconds);
			component.RotateBonesToTargetMgr.GetActivateBones(outMap);
			component.RotateBonesToTargetMgr.GetTargetOffset(ref outOffset);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetSightDirectLimitAngles(int entityId, float horizontalAngle = 180f, float verticalDownAngle = -90f, float verticalUpAngle = 90f)
	{
		EntitySystem.Instance.GetComponent<BaseAnimationComponent>(entityId)?.SetSightLimit(new float[2]
		{
			0f - horizontalAngle,
			horizontalAngle
		}, new float[2] { verticalDownAngle, verticalUpAngle }, changeDefaultValue: true);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetRotateBonesToTagertDefault(int entityId, FVector defaultTargetOffset, float lerpSpeed = 1000f, float targetUpdateThreshold = 100f)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component != null && component.RotateBonesToTargetMgr != null)
		{
			component.RotateBonesToTargetMgr.SetDefaultTarget(defaultTargetOffset, lerpSpeed, targetUpdateThreshold);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetRotateBonesToTagertWithTime(int entityId, ref TArray<string> boneNames, float timeLength)
	{
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component != null && component.RotateBonesToTargetMgr != null)
		{
			component.RotateBonesToTargetMgr.SetBoneToTarget(boneNames, timeLength);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsMeshAnimBlueprintFunctionLibrary.TsMeshAnimBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsMeshAnimBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsMeshAnimBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsMeshAnimBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_MainAnimInstance_Implementation(__MainAnimInstance_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		UAnimInstance? val = MainAnimInstance(__Params->entityId);
		*num = ((val != null) ? ((UnrealObject)val).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_MainAnimInstanceForVehicle_Implementation(__MainAnimInstanceForVehicle_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		UAnimInstance? val = MainAnimInstanceForVehicle(__Params->entityId);
		*num = ((val != null) ? ((UnrealObject)val).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_GetSightDirect_Implementation(__GetSightDirect_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetSightDirect(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetHeadBaseYawBuffer_Implementation(__GetHeadBaseYawBuffer_FunctionParams* __Params)
	{
		__Params->__Result = GetHeadBaseYawBuffer(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetHulu_Implementation(__GetHulu_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		UMeshComponent? hulu = GetHulu(__Params->entityId);
		*num = ((hulu != null) ? ((UnrealObject)hulu).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_GetBattleIdleTime_Implementation(__GetBattleIdleTime_FunctionParams* __Params)
	{
		__Params->__Result = GetBattleIdleTime(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetDisableBlink_Implementation(__GetDisableBlink_FunctionParams* __Params)
	{
		__Params->__Result = GetDisableBlink(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetIgnoreMontageBlinkCurve_Implementation(__GetIgnoreMontageBlinkCurve_FunctionParams* __Params)
	{
		__Params->__Result = GetIgnoreMontageBlinkCurve(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_EnterBattleIdle_Implementation(__EnterBattleIdle_FunctionParams* __Params)
	{
		EnterBattleIdle(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetTransformWithModelBuffer_Implementation(__SetTransformWithModelBuffer_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SetTransformWithModelBuffer(__Params->entityId, __Params->transform, __Params->timeLength);
	}

	protected unsafe static void __CPPCALL_SetSightDirectEnable_Implementation(__SetSightDirectEnable_FunctionParams* __Params)
	{
		SetSightDirectEnable(__Params->entityId, __Params->v);
	}

	protected unsafe static void __CPPCALL_HideWeaponsWhenHideBones_Implementation(__HideWeaponsWhenHideBones_FunctionParams* __Params)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		HideWeaponsWhenHideBones(__Params->entityId, __Params->hide, __Params->socketName);
	}

	protected unsafe static void __CPPCALL_ChangeWeaponHangState_Implementation(__ChangeWeaponHangState_FunctionParams* __Params)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		TArray<FName> sockets = new TArray<FName>((nint)(&__Params->sockets), true, true);
		TArray<FTransform> transforms = new TArray<FTransform>((nint)(&__Params->transforms), true, true);
		ChangeWeaponHangState(__Params->entityId, __Params->weaponState, __Params->lerpTime, ref sockets, ref transforms);
		if (sockets != null)
		{
			((UnrealProxyObject)sockets).CopyTo((nint)(&__Params->sockets), default(UScriptStructStackOnlyPtr));
		}
		if (transforms != null)
		{
			((UnrealProxyObject)transforms).CopyTo((nint)(&__Params->transforms), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_GetCurrentWeaponHangState_Implementation(__GetCurrentWeaponHangState_FunctionParams* __Params)
	{
		__Params->__Result = GetCurrentWeaponHangState(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetIsCurrentWeaponHideEffectPlaying_Implementation(__GetIsCurrentWeaponHideEffectPlaying_FunctionParams* __Params)
	{
		__Params->__Result = GetIsCurrentWeaponHideEffectPlaying(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_ChangeWeapon_Implementation(__ChangeWeapon_FunctionParams* __Params)
	{
		SWeaponSocketItem weaponSocket = new SWeaponSocketItem((nint)(&__Params->weaponSocket), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		ChangeWeapon(__Params->entityId, weaponSocket);
	}

	protected unsafe static void __CPPCALL_GetRandomStandActionIndex_Implementation(__GetRandomStandActionIndex_FunctionParams* __Params)
	{
		__Params->__Result = GetRandomStandActionIndex(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_HideWeapon_Implementation(__HideWeapon_FunctionParams* __Params)
	{
		HideWeapon(__Params->entityId, __Params->hide, __Params->index, __Params->hideEffect, __Params->useHighPriority);
	}

	protected unsafe static void __CPPCALL_HideHulu_Implementation(__HideHulu_FunctionParams* __Params)
	{
		HideHulu(__Params->entityId, __Params->bHidden);
	}

	protected unsafe static void __CPPCALL_GetDegMovementSlope_Implementation(__GetDegMovementSlope_FunctionParams* __Params)
	{
		__Params->__Result = GetDegMovementSlope(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetRoleFootStepState_Implementation(__GetRoleFootStepState_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetRoleFootStepState(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_SetIkMeshOffset_Implementation(__SetIkMeshOffset_FunctionParams* __Params)
	{
		SetIkMeshOffset(__Params->entityId, __Params->offset);
	}

	protected unsafe static void __CPPCALL_GetWeaponBreachLevel_Implementation(__GetWeaponBreachLevel_FunctionParams* __Params)
	{
		__Params->__Result = GetWeaponBreachLevel(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_UpdateAnimInfoMeshAnim_Implementation(__UpdateAnimInfoMeshAnim_FunctionParams* __Params)
	{
		BP_ABPLogicParams_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_ABPLogicParams_C>(__Params->animLogicParams);
		UpdateAnimInfoMeshAnim(__Params->entityId, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_UpdateAnimInfoMeshAnimRoleNpc_Implementation(__UpdateAnimInfoMeshAnimRoleNpc_FunctionParams* __Params)
	{
		BP_ABPLogicParams_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_ABPLogicParams_C>(__Params->animLogicParams);
		UpdateAnimInfoMeshAnimRoleNpc(__Params->entityId, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_UpdateAnimInfoHoldingHandsRoleNpc_Implementation(__UpdateAnimInfoHoldingHandsRoleNpc_FunctionParams* __Params)
	{
		BP_ABPLogicParams_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_ABPLogicParams_C>(__Params->animLogicParams);
		UpdateAnimInfoHoldingHandsRoleNpc(__Params->entityId, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_UpdateAnimInfoByAbp_Implementation(__UpdateAnimInfoByAbp_FunctionParams* __Params)
	{
		UpdateAnimInfoByAbp(BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimInstance>(__Params->abp), __Params->entityId, __Params->deltaTime);
	}

	protected unsafe static void __CPPCALL_UpdateFootstepAudioEvent_Implementation(__UpdateFootstepAudioEvent_FunctionParams* __Params)
	{
		SFootstepAudioEventParam parameters = new SFootstepAudioEventParam((nint)(&__Params->parameters), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UpdateFootstepAudioEvent(__Params->entityId, __Params->roleEntityId, parameters);
	}

	protected unsafe static void __CPPCALL_ChangeTickOverlap_Implementation(__ChangeTickOverlap_FunctionParams* __Params)
	{
		ChangeTickOverlap(__Params->entityId, __Params->overlap);
	}

	protected unsafe static void __CPPCALL_AnimTurnLog_Implementation(__AnimTurnLog_FunctionParams* __Params)
	{
		AnimTurnLog(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_IsNpcTurning_Implementation(__IsNpcTurning_FunctionParams* __Params)
	{
		__Params->__Result = IsNpcTurning(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetSightSpeedAndRatio_Implementation(__SetSightSpeedAndRatio_FunctionParams* __Params)
	{
		SetSightSpeedAndRatio(__Params->entityId, __Params->speed, __Params->ratio);
	}

	protected unsafe static void __CPPCALL_UpdateAndGetRotateBonesMap_Implementation(__UpdateAndGetRotateBonesMap_FunctionParams* __Params)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		TMap<string, float> outMap = new TMap<string, float>((nint)(&__Params->outMap), true, true);
		UpdateAndGetRotateBonesMap(__Params->entityId, __Params->deltaSeconds, ref outMap, ref __Params->outOffset);
		if (outMap != null)
		{
			((UnrealProxyObject)outMap).CopyTo((nint)(&__Params->outMap), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_SetSightDirectLimitAngles_Implementation(__SetSightDirectLimitAngles_FunctionParams* __Params)
	{
		SetSightDirectLimitAngles(__Params->entityId, __Params->horizontalAngle, __Params->verticalDownAngle, __Params->verticalUpAngle);
	}

	protected unsafe static void __CPPCALL_SetRotateBonesToTagertDefault_Implementation(__SetRotateBonesToTagertDefault_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SetRotateBonesToTagertDefault(__Params->entityId, __Params->defaultTargetOffset, __Params->lerpSpeed, __Params->targetUpdateThreshold);
	}

	protected unsafe static void __CPPCALL_SetRotateBonesToTagertWithTime_Implementation(__SetRotateBonesToTagertWithTime_FunctionParams* __Params)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		TArray<string> boneNames = new TArray<string>((nint)(&__Params->boneNames), true, true);
		SetRotateBonesToTagertWithTime(__Params->entityId, ref boneNames, __Params->timeLength);
		if (boneNames != null)
		{
			((UnrealProxyObject)boneNames).CopyTo((nint)(&__Params->boneNames), default(UScriptStructStackOnlyPtr));
		}
	}
}
