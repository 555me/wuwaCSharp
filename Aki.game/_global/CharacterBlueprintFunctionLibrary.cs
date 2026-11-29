using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Data.Entity.Struct;
using AkiClient.Game.Aki.Data.Fight.Struct;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/CharacterBlueprintFunctionLibrary.CharacterBlueprintFunctionLibrary_C")]
public class CharacterBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetPartCollisionSwitch_FunctionParams
	{
		[FieldOffset(0)]
		public nint character;

		[FieldOffset(8)]
		public FString compName;

		[FieldOffset(24)]
		public bool isBlockPawn;

		[FieldOffset(25)]
		public bool isBulletDetect;

		[FieldOffset(26)]
		public bool isBlockCamera;

		[FieldOffset(27)]
		public bool isActiveOcclusionDither;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __ResetPartCollisionSwitch_FunctionParams
	{
		[FieldOffset(0)]
		public nint character;

		[FieldOffset(8)]
		public FString compName;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetCharacterActorByEntityId_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __CharacterOperationRecord_FunctionParams
	{
		[FieldOffset(0)]
		public bool open;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetStatisticsOpen_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SaveCharacterOperationRecord_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetOperationRecordCount_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __CleanupOperationRecord_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetHalfLengthRecord_FunctionParams
	{
		[FieldOffset(0)]
		public float sideLenHalf;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetCombatStarted_FunctionParams
	{
		[FieldOffset(0)]
		public bool started;

		[FieldOffset(4)]
		public int attackerIndex;

		[FieldOffset(8)]
		public int targetIndex;

		[FieldOffset(12)]
		public bool isDamage;

		[FieldOffset(13)]
		public bool isCure;

		[FieldOffset(14)]
		public bool isSkillUsed;

		[FieldOffset(15)]
		public bool isState;

		[FieldOffset(16)]
		public bool isKill;

		[FieldOffset(17)]
		public bool isReborn;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetTypeOpen_FunctionParams
	{
		[FieldOffset(0)]
		public bool isDamage;

		[FieldOffset(1)]
		public bool isCure;

		[FieldOffset(2)]
		public bool isSkillUsed;

		[FieldOffset(3)]
		public bool isState;

		[FieldOffset(4)]
		public bool isKill;

		[FieldOffset(5)]
		public bool isReborn;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetAttackerCombatEntities_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetTargetCombatEntities_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetCurrentAttacker_FunctionParams
	{
		[FieldOffset(0)]
		public int index;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetCurrentTarget_FunctionParams
	{
		[FieldOffset(0)]
		public int index;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetItemsReset_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __OnItemsResetFinished_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetSubItemsListView_FunctionParams
	{
		[FieldOffset(0)]
		public int startIndex;

		[FieldOffset(4)]
		public int length;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetItemListViewCount_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __TestLeaveSplineMove_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetBaseCharacterTransform_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FTransformDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetActorExtraSkeletalMeshComponent_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint skeletalMeshComponent;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CanCharacterMonsterOrSummonedDisplayEffect_FunctionParams
	{
		[FieldOffset(0)]
		public nint owner;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __DetachFromHost_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(4)]
		public bool isDetachFollower;

		[FieldOffset(5)]
		public bool isRecursion;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetCharacterGravityDirect_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetCharacterGravityUp_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetGravityDirect_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FVectorDouble gravityDirect;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __EnableSelfCentered_FunctionParams
	{
		[FieldOffset(0)]
		public byte selfCenteredMode;

		[FieldOffset(4)]
		public float timeDilation;

		[FieldOffset(8)]
		public float duration;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __DisableSelfCentered_FunctionParams
	{
		[FieldOffset(0)]
		public byte selfCenteredMode;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __IsAnySelfCenteredModeEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __IsSelfCenteredModeEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public byte selfCenteredMode;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetEntityForeverTimeDilation_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public SEntityTimeDilation __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetSelfCenteredMode_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetSelfCenteredTimeDilation_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetInverseSelfCenteredTimeDilation_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetPlanarReflectionShowPlayers_FunctionParams
	{
		[FieldOffset(0)]
		public nint comp;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetCharacterDirectlySightLockEnableState_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(4)]
		public bool bEnable;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __SetCharacterSightLockBoneLimit_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(4)]
		public float yawMin;

		[FieldOffset(8)]
		public float yawMax;

		[FieldOffset(12)]
		public float pitchMin;

		[FieldOffset(16)]
		public float pitchMax;

		[FieldOffset(20)]
		public float assistLimit;

		[FieldOffset(24)]
		public FVector sightDirectInSightBone;

		[FieldOffset(36)]
		public FVector upAxisInSightBone;

		[FieldOffset(48)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __RestoreSightLockBoneLimit_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetCharacterMovementModeInfo_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetCharacterMovementStateInfo_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetVehicleMovementModeInfo_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetVehicleMovementStateInfo_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	private const string SAVE_PATH = "Statistics/FightDataRecord/";

	private static SEntityTimeDilation _entityTimeDilation;

	private static TimerHandle? ResumeTimeHandle;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/CharacterBlueprintFunctionLibrary.CharacterBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	static CharacterBlueprintFunctionLibrary()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_entityTimeDilation = default;
	}

	public static void ResetStaticDefaultValue()
	{
		_entityTimeDilation = default;
		ResumeTimeHandle = null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetPartCollisionSwitch(TsBaseCharacter character, string compName, bool isBlockPawn, bool isBulletDetect, bool isBlockCamera, bool isActiveOcclusionDither)
	{
		if (((UnrealObject)character).IsValid())
		{
			CharacterActorComponent? characterActorComponent = character.CharacterActorComponent;
			if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid)
			{
				character.CharacterActorComponent.SetPartCollisionSwitch(compName, isBlockPawn, isBulletDetect, isBlockCamera, isActiveOcclusionDither);
				return;
			}
		}
		Log.Instance.Error((ELogModule)29, (ELogAuthor)21, "传入的character为空", default(ReadOnlySpan<(string, object)>));
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ResetPartCollisionSwitch(TsBaseCharacter character, string compName)
	{
		CharacterActorComponent characterActorComponent = character.CharacterActorComponent;
		SPartHitEffect partConf = characterActorComponent.GetPartConf(compName);
		if ((UnrealScriptStructProxy)(object)partConf != (UnrealScriptStructProxy)null)
		{
			characterActorComponent.SetPartCollisionSwitch(compName, partConf.IsBlockPawn, partConf.IsBulletDetect, partConf.IsBlockCamera, partConf.IsActiveOcclusionDither);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static TsBaseCharacter? GetCharacterActorByEntityId(int id)
	{
		Entity val = EntitySystem.Instance.Get(id);
		if (val == null || !((ObjectBase)val).Valid)
		{
			return null;
		}
		return val.GetComponent<CharacterActorComponent>()?.Owner as TsBaseCharacter;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void CharacterOperationRecord(bool open)
	{
		CharacterStatisticsComponent.OperationRecord(open);
		if (open)
		{
			CharacterGasDebugComponent.BeginRecord();
		}
		else
		{
			CharacterGasDebugComponent.EndRecord();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool GetStatisticsOpen()
	{
		return CharacterStatisticsComponent.OpenOperationRecord;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool SaveCharacterOperationRecord()
	{
		CharacterGasDebugComponent.EndRecord();
		string text = CharacterStatisticsComponent.ExportRecord();
		if (text == null)
		{
			return false;
		}
		if (UKuroStaticLibrary.SaveStringToFile(text, UBlueprintPathsLibrary.ProjectSavedDir() + "Statistics/FightDataRecord/OperationRecord.csv", true) && SaveCharacterStatisticsData())
		{
			return true;
		}
		return false;
	}

	public static bool SaveCharacterStatisticsData()
	{
		string text = CharacterStatisticsComponent.ExportStatisticsByAttackType();
		string text2 = CharacterStatisticsComponent.ExportStatisticsBySkillType();
		bool flag = text.Length == 0;
		bool flag2 = text2.Length == 0;
		if (flag | flag2)
		{
			return false;
		}
		string text3 = UBlueprintPathsLibrary.ProjectSavedDir();
		bool flag3 = UKuroStaticLibrary.SaveStringToFile(text, text3 + "Statistics/FightDataRecord/DamageStatisticsRecord_B.csv", true);
		bool flag4 = UKuroStaticLibrary.SaveStringToFile(text2, text3 + "Statistics/FightDataRecord/DamageStatisticsRecord_A.csv", true);
		if (flag3 & flag4)
		{
			return true;
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static float GetOperationRecordCount()
	{
		return CharacterStatisticsComponent.OperationRecordCount();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void CleanupOperationRecord()
	{
		CharacterStatisticsComponent.CleanupOperationRecord();
		CharacterStatisticsComponent.CleanupRecordData();
		CharacterGasDebugComponent.CleanupRecord();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetHalfLengthRecord(float sideLenHalf)
	{
		CharacterStatisticsComponent.HalfLengthRecordSquared = Math.Pow(sideLenHalf, 2.0);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetCombatStarted(bool started, int attackerIndex, int targetIndex, bool isDamage, bool isCure, bool isSkillUsed, bool isState, bool isKill, bool isReborn)
	{
		List<ECombatDataType> list = new List<ECombatDataType>();
		if (isDamage)
		{
			list.Add(ECombatDataType.Damage);
		}
		if (isCure)
		{
			list.Add(ECombatDataType.Heal);
		}
		if (isSkillUsed)
		{
			list.Add(ECombatDataType.SkillUsed);
		}
		if (isState)
		{
			list.Add(ECombatDataType.State);
		}
		if (isKill)
		{
			list.Add(ECombatDataType.Kill);
		}
		if (isReborn)
		{
			list.Add(ECombatDataType.Revive);
		}
		CharacterStatisticsComponent.SetCombatStarted(started, list, attackerIndex, targetIndex);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetTypeOpen(bool isDamage, bool isCure, bool isSkillUsed, bool isState, bool isKill, bool isReborn)
	{
		List<ECombatDataType> list = new List<ECombatDataType>();
		if (isDamage)
		{
			list.Add(ECombatDataType.Damage);
		}
		if (isCure)
		{
			list.Add(ECombatDataType.Heal);
		}
		if (isSkillUsed)
		{
			list.Add(ECombatDataType.SkillUsed);
		}
		if (isState)
		{
			list.Add(ECombatDataType.State);
		}
		if (isKill)
		{
			list.Add(ECombatDataType.Kill);
		}
		if (isReborn)
		{
			list.Add(ECombatDataType.Revive);
		}
		CharacterStatisticsComponent.SetTypeOpen(list);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static TArray<string> GetAttackerCombatEntities()
	{
		return CharacterStatisticsComponent.GetAttackerCombatEntities();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static TArray<string> GetTargetCombatEntities()
	{
		return CharacterStatisticsComponent.GetTargetCombatEntities();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetCurrentAttacker(int index)
	{
		CharacterStatisticsComponent.SetCurrentAttacker(index);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetCurrentTarget(int index)
	{
		CharacterStatisticsComponent.SetCurrentTarget(index);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool GetItemsReset()
	{
		return CharacterStatisticsComponent.ItemReset;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void OnItemsResetFinished()
	{
		CharacterStatisticsComponent.OnItemsResetFinished();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static TArray<string> GetSubItemsListView(int startIndex, int length)
	{
		return CharacterStatisticsComponent.GetSubItemsListView(startIndex, length);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int GetItemListViewCount()
	{
		return CharacterStatisticsComponent.GetItemListViewCount();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void TestLeaveSplineMove(TsBaseCharacter actor)
	{
		actor.GetEntityNoBlueprint().GetComponent<CharacterSplineMoveComponent>().EndSplineMove(1);
		CameraController.Instance.MainModel.FightCamera.LogicComponent.ExitCameraSpline();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FTransformDouble GetBaseCharacterTransform()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		return (Global.BaseCharacter?.CharacterActorComponent)?.ActorTransform ?? MathUtils.Instance.DefaultTransformDouble;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetActorExtraSkeletalMeshComponent(int entityId, USkeletalMeshComponent skeletalMeshComponent)
	{
		EntityHandle handle = CharacterModel.Instance.GetHandle(entityId);
		if (handle != null)
		{
			WorldEntity? entity = handle.Entity;
			((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null)?.AddExtraSkeletalMeshComponent(skeletalMeshComponent);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool CanCharacterMonsterOrSummonedDisplayEffect(TsBaseCharacter owner)
	{
		if (owner == null)
		{
			return true;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(owner.EntityId);
		if (entityById == null || !entityById.Valid)
		{
			return true;
		}
		if (!CharacterUtils.CanCharacterMonsterOrSummonedDisplayEffect(entityById))
		{
			return false;
		}
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void DetachFromHost(int id, bool isDetachFollower, bool isRecursion)
	{
		Entity val = EntitySystem.Instance.Get(id);
		if (val != null && ((ObjectBase)val).Valid)
		{
			CharacterAttachComponent component = val.GetComponent<CharacterAttachComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				component.DetachFromHost(isDetachFollower, isRecursion, isNotifyServer: true);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FVectorDouble GetCharacterGravityDirect()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		return GravityUtils.Instance.GetGravityDirectForActor(Global.BaseCharacter?.CharacterActorComponent).ToUeVector(false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FVectorDouble GetCharacterGravityUp()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		return GravityUtils.Instance.GetGravityUpForActor(Global.BaseCharacter?.CharacterActorComponent).ToUeVector(false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetGravityDirect(int entityId, FVectorDouble gravityDirect)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityId);
		if (entityById != null && entityById.Valid)
		{
			BaseGravityComponent component = ((Entity)entityById.Entity).GetComponent<BaseGravityComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				component.SetGravityByPriority(0, (IVector)(object)gravityDirect);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void EnableSelfCentered(ESelfCenteredMode selfCenteredMode, float timeDilation, float duration)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		if (ResumeTimeHandle != null && ResumeTimeHandle.Valid())
		{
			TimerSystem.Instance.Remove(ResumeTimeHandle);
			ResumeTimeHandle = null;
		}
		float interval = duration * (float)TimeUtil.Instance.InverseMillisecond * timeDilation;
		CharacterController.Instance.EnterSelfCenteredMode(selfCenteredMode, timeDilation, duration);
		if (!(interval > 0f))
		{
			return;
		}
		ResumeTimeHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("selfCenteredMode", selfCenteredMode);
			buffer2[1] = ("timeDilation", timeDilation);
			buffer2[2] = ("interval(ms)", interval);
			buffer2[3] = ("timerHandle.Id", ResumeTimeHandle?.Id);
			instance2.Info((ELogModule)279, (ELogAuthor)58, "EnableSelfCentered StopTimerSystem", (ReadOnlySpan<(string, object)>)buffer2);
			if (selfCenteredMode == ESelfCenteredMode.Skill)
			{
				CharacterController.Instance.ExitSkillSelfCenteredMode();
			}
			else
			{
				CharacterController.Instance.ExitSelfCenteredMode(selfCenteredMode);
			}
			if (ResumeTimeHandle != null && ResumeTimeHandle.Valid())
			{
				TimerSystem.Instance.Remove(ResumeTimeHandle);
				ResumeTimeHandle = null;
			}
		}), (float)(int)interval, (Stat)null, (string)null, true, 1f);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("timeDilation", timeDilation);
		buffer[1] = ("selfCenteredMode", selfCenteredMode);
		buffer[2] = ("interval(ms)", interval);
		buffer[3] = ("timerHandle.Id", ResumeTimeHandle?.Id);
		instance.Info((ELogModule)279, (ELogAuthor)58, "EnableSelfCentered EnableTimerSystem", (ReadOnlySpan<(string, object)>)buffer);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void DisableSelfCentered(ESelfCenteredMode selfCenteredMode)
	{
		CharacterController.Instance.ExitSelfCenteredMode(selfCenteredMode);
		Log.Instance.Info((ELogModule)279, (ELogAuthor)58, "DisableSelfCentered", new ReadOnlySpan<(string, object)>(("selfCenteredMode", (object)selfCenteredMode)));
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool IsAnySelfCenteredModeEnabled()
	{
		return CharacterModel.Instance?.EnabledSelfCentered ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool IsSelfCenteredModeEnabled(ESelfCenteredMode selfCenteredMode)
	{
		return CharacterController.Instance.IsSelfCenteredModeEnabled(selfCenteredMode);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static SEntityTimeDilation GetEntityForeverTimeDilation(int entityId)
	{
		_entityTimeDilation.SourceType = -1;
		PawnTimeScaleComponent component = EntitySystem.Instance.GetComponent<PawnTimeScaleComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return _entityTimeDilation;
		}
		ForeverTimeScale topForeverTimeScaleConfig = component.GetTopForeverTimeScaleConfig();
		if (topForeverTimeScaleConfig == null)
		{
			return _entityTimeDilation;
		}
		_entityTimeDilation.SourceType = (int)topForeverTimeScaleConfig.SourceType;
		_entityTimeDilation.TimeDilation = topForeverTimeScaleConfig.TimeDilation;
		return _entityTimeDilation;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static ESelfCenteredMode GetSelfCenteredMode()
	{
		return CharacterModel.Instance.SelfCenteredMode;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static float GetSelfCenteredTimeDilation()
	{
		return CharacterModel.Instance.SelfCenteredTimeDilation;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static float GetInverseSelfCenteredTimeDilation()
	{
		return CharacterModel.Instance.InverseSelfCenteredTimeDilation;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetPlanarReflectionShowPlayers(UPlanarReflectionComponent comp)
	{
		foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems())
		{
			EntityHandle? entityHandle = teamItem.EntityHandle;
			object obj;
			if (entityHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				obj = ((entity == null) ? null : ((Entity)entity).GetComponent<CharacterActorComponent>()?.Owner);
			}
			if (obj is TsBaseCharacter tsBaseCharacter)
			{
				((USceneCaptureComponent)comp).ShowOnlyActors.Add((AActor)(object)tsBaseCharacter);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetCharacterDirectlySightLockEnableState(int id, bool bEnable)
	{
		Entity val = EntitySystem.Instance.Get(id);
		if (val != null && ((ObjectBase)val).Valid)
		{
			val.GetComponent<CharacterAnimationComponent>()?.SetDirectlySightEnableState(bEnable, "通过蓝图接口设置");
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetCharacterSightLockBoneLimit(int id, float yawMin = -23f, float yawMax = 23f, float pitchMin = -10f, float pitchMax = 13f, float assistLimit = 5f, FVector sightDirectInSightBone = default(FVector), FVector upAxisInSightBone = default(FVector))
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Entity val = EntitySystem.Instance.Get(id);
		if (val != null && ((ObjectBase)val).Valid)
		{
			val.GetComponent<CharacterAnimationComponent>()?.SetSightBoneLimit(yawMin, yawMax, pitchMin, pitchMax, assistLimit, sightDirectInSightBone, upAxisInSightBone);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void RestoreSightLockBoneLimit(int id)
	{
		Entity val = EntitySystem.Instance.Get(id);
		if (val != null && ((ObjectBase)val).Valid)
		{
			val.GetComponent<CharacterAnimationComponent>()?.RestoreSightBoneLimit();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static string GetCharacterMovementModeInfo(int id)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		Entity val = EntitySystem.Instance.Get(id);
		if (val == null || !((ObjectBase)val).Valid)
		{
			return "";
		}
		UCharacterMovementComponent val2 = val.GetComponent<CharacterMoveComponent>()?.CharacterMovement;
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			return "";
		}
		CharacterUnifiedStateComponent component = val.GetComponent<CharacterUnifiedStateComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return "";
		}
		return "Mode: " + ((object)TEnumAsByte<EMovementMode>.op_Implicit(val2.MovementMode)/*cast due to constrained. prefix*/).ToString() + ", CustomMode: " + CharacterUtils.GetCustomMovementModeName(val2.CustomMovementMode);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static string GetCharacterMovementStateInfo(int id)
	{
		Entity val = EntitySystem.Instance.Get(id);
		if ((!((val != null) ? new bool?(((ObjectBase)val).Valid) : ((bool?)null))) ?? true)
		{
			return "";
		}
		UCharacterMovementComponent val2 = val.GetComponent<CharacterMoveComponent>()?.CharacterMovement;
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			return "";
		}
		CharacterUnifiedStateComponent component = val.GetComponent<CharacterUnifiedStateComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return "";
		}
		return "PositionState: " + component.PositionState.ToString() + ", MoveState: " + component.MoveState;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static string GetVehicleMovementModeInfo(int id)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		Entity val = EntitySystem.Instance.Get(id);
		if (val == null || !((ObjectBase)val).Valid)
		{
			return "";
		}
		VehicleMoveComponent component = val.GetComponent<VehicleMoveComponent>();
		UKuroVehicleMovementComponent val2 = component?.VehicleMovement;
		if (component == null || !((EntityComponent)component).Valid || val2 == null || !((UnrealObject)val2).IsValid())
		{
			return "";
		}
		return "Mode: " + CharacterUtils.GetVehicleMovementModeName(TEnumAsByte<EKuroVehicleMovementMode>.op_Implicit(val2.MovementMode)) + ", ";
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static string GetVehicleMovementStateInfo(int id)
	{
		Entity val = EntitySystem.Instance.Get(id);
		if (val == null || !((ObjectBase)val).Valid)
		{
			return "";
		}
		VehicleMoveComponent component = val.GetComponent<VehicleMoveComponent>();
		if (component == null || !((EntityComponent)component).Valid || component.VehicleMovement == null || !((UnrealObject)component.VehicleMovement).IsValid())
		{
			return "";
		}
		string text = "";
		if (component is MotorcycleMoveComponent motorcycleMoveComponent)
		{
			text = ", Drifting: " + (motorcycleMoveComponent.DriftingState ? "true" : "false");
		}
		return "IsMoving: " + (component.IsMoving ? "true" : "false") + ", IsStandardGravity: " + (component.IsStandardGravity ? "true" : "false") + text;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/CharacterBlueprintFunctionLibrary.CharacterBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public CharacterBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public CharacterBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected CharacterBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_SetPartCollisionSwitch_Implementation(__SetPartCollisionSwitch_FunctionParams* __Params)
	{
		TsBaseCharacter orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(__Params->character);
		string compName = FString.ToString((void*)(&__Params->compName));
		SetPartCollisionSwitch(orCreateUObjectByNativePointer, compName, __Params->isBlockPawn, __Params->isBulletDetect, __Params->isBlockCamera, __Params->isActiveOcclusionDither);
	}

	protected unsafe static void __CPPCALL_ResetPartCollisionSwitch_Implementation(__ResetPartCollisionSwitch_FunctionParams* __Params)
	{
		TsBaseCharacter orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(__Params->character);
		string compName = FString.ToString((void*)(&__Params->compName));
		ResetPartCollisionSwitch(orCreateUObjectByNativePointer, compName);
	}

	protected unsafe static void __CPPCALL_GetCharacterActorByEntityId_Implementation(__GetCharacterActorByEntityId_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		TsBaseCharacter? characterActorByEntityId = GetCharacterActorByEntityId(__Params->id);
		*num = ((characterActorByEntityId != null) ? ((UnrealObject)characterActorByEntityId).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_CharacterOperationRecord_Implementation(__CharacterOperationRecord_FunctionParams* __Params)
	{
		CharacterOperationRecord(__Params->open);
	}

	protected unsafe static void __CPPCALL_GetStatisticsOpen_Implementation(__GetStatisticsOpen_FunctionParams* __Params)
	{
		__Params->__Result = GetStatisticsOpen();
	}

	protected unsafe static void __CPPCALL_SaveCharacterOperationRecord_Implementation(__SaveCharacterOperationRecord_FunctionParams* __Params)
	{
		__Params->__Result = SaveCharacterOperationRecord();
	}

	protected unsafe static void __CPPCALL_GetOperationRecordCount_Implementation(__GetOperationRecordCount_FunctionParams* __Params)
	{
		__Params->__Result = GetOperationRecordCount();
	}

	protected unsafe static void __CPPCALL_CleanupOperationRecord_Implementation(__CleanupOperationRecord_FunctionParams* __Params)
	{
		CleanupOperationRecord();
	}

	protected unsafe static void __CPPCALL_SetHalfLengthRecord_Implementation(__SetHalfLengthRecord_FunctionParams* __Params)
	{
		SetHalfLengthRecord(__Params->sideLenHalf);
	}

	protected unsafe static void __CPPCALL_SetCombatStarted_Implementation(__SetCombatStarted_FunctionParams* __Params)
	{
		SetCombatStarted(__Params->started, __Params->attackerIndex, __Params->targetIndex, __Params->isDamage, __Params->isCure, __Params->isSkillUsed, __Params->isState, __Params->isKill, __Params->isReborn);
	}

	protected unsafe static void __CPPCALL_SetTypeOpen_Implementation(__SetTypeOpen_FunctionParams* __Params)
	{
		SetTypeOpen(__Params->isDamage, __Params->isCure, __Params->isSkillUsed, __Params->isState, __Params->isKill, __Params->isReborn);
	}

	protected unsafe static void __CPPCALL_GetAttackerCombatEntities_Implementation(__GetAttackerCombatEntities_FunctionParams* __Params)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		TArray<string> attackerCombatEntities = GetAttackerCombatEntities();
		if (attackerCombatEntities != null)
		{
			((UnrealProxyObject)attackerCombatEntities).CopyTo((nint)(&__Params->__Result), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_GetTargetCombatEntities_Implementation(__GetTargetCombatEntities_FunctionParams* __Params)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		TArray<string> targetCombatEntities = GetTargetCombatEntities();
		if (targetCombatEntities != null)
		{
			((UnrealProxyObject)targetCombatEntities).CopyTo((nint)(&__Params->__Result), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_SetCurrentAttacker_Implementation(__SetCurrentAttacker_FunctionParams* __Params)
	{
		SetCurrentAttacker(__Params->index);
	}

	protected unsafe static void __CPPCALL_SetCurrentTarget_Implementation(__SetCurrentTarget_FunctionParams* __Params)
	{
		SetCurrentTarget(__Params->index);
	}

	protected unsafe static void __CPPCALL_GetItemsReset_Implementation(__GetItemsReset_FunctionParams* __Params)
	{
		__Params->__Result = GetItemsReset();
	}

	protected unsafe static void __CPPCALL_OnItemsResetFinished_Implementation(__OnItemsResetFinished_FunctionParams* __Params)
	{
		OnItemsResetFinished();
	}

	protected unsafe static void __CPPCALL_GetSubItemsListView_Implementation(__GetSubItemsListView_FunctionParams* __Params)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		TArray<string> subItemsListView = GetSubItemsListView(__Params->startIndex, __Params->length);
		if (subItemsListView != null)
		{
			((UnrealProxyObject)subItemsListView).CopyTo((nint)(&__Params->__Result), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_GetItemListViewCount_Implementation(__GetItemListViewCount_FunctionParams* __Params)
	{
		__Params->__Result = GetItemListViewCount();
	}

	protected unsafe static void __CPPCALL_TestLeaveSplineMove_Implementation(__TestLeaveSplineMove_FunctionParams* __Params)
	{
		TestLeaveSplineMove(BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(__Params->actor));
	}

	protected unsafe static void __CPPCALL_GetBaseCharacterTransform_Implementation(__GetBaseCharacterTransform_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetBaseCharacterTransform());
	}

	protected unsafe static void __CPPCALL_SetActorExtraSkeletalMeshComponent_Implementation(__SetActorExtraSkeletalMeshComponent_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(__Params->skeletalMeshComponent);
		SetActorExtraSkeletalMeshComponent(__Params->entityId, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_CanCharacterMonsterOrSummonedDisplayEffect_Implementation(__CanCharacterMonsterOrSummonedDisplayEffect_FunctionParams* __Params)
	{
		TsBaseCharacter orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(__Params->owner);
		__Params->__Result = CanCharacterMonsterOrSummonedDisplayEffect(orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_DetachFromHost_Implementation(__DetachFromHost_FunctionParams* __Params)
	{
		DetachFromHost(__Params->id, __Params->isDetachFollower, __Params->isRecursion);
	}

	protected unsafe static void __CPPCALL_GetCharacterGravityDirect_Implementation(__GetCharacterGravityDirect_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetCharacterGravityDirect());
	}

	protected unsafe static void __CPPCALL_GetCharacterGravityUp_Implementation(__GetCharacterGravityUp_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetCharacterGravityUp());
	}

	protected unsafe static void __CPPCALL_SetGravityDirect_Implementation(__SetGravityDirect_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SetGravityDirect(__Params->entityId, __Params->gravityDirect);
	}

	protected unsafe static void __CPPCALL_EnableSelfCentered_Implementation(__EnableSelfCentered_FunctionParams* __Params)
	{
		EnableSelfCentered((ESelfCenteredMode)__Params->selfCenteredMode, __Params->timeDilation, __Params->duration);
	}

	protected unsafe static void __CPPCALL_DisableSelfCentered_Implementation(__DisableSelfCentered_FunctionParams* __Params)
	{
		DisableSelfCentered((ESelfCenteredMode)__Params->selfCenteredMode);
	}

	protected unsafe static void __CPPCALL_IsAnySelfCenteredModeEnabled_Implementation(__IsAnySelfCenteredModeEnabled_FunctionParams* __Params)
	{
		__Params->__Result = IsAnySelfCenteredModeEnabled();
	}

	protected unsafe static void __CPPCALL_IsSelfCenteredModeEnabled_Implementation(__IsSelfCenteredModeEnabled_FunctionParams* __Params)
	{
		ESelfCenteredMode selfCenteredMode = (ESelfCenteredMode)__Params->selfCenteredMode;
		__Params->__Result = IsSelfCenteredModeEnabled(selfCenteredMode);
	}

	protected unsafe static void __CPPCALL_GetEntityForeverTimeDilation_Implementation(__GetEntityForeverTimeDilation_FunctionParams* __Params)
	{
		__Params->__Result = GetEntityForeverTimeDilation(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetSelfCenteredMode_Implementation(__GetSelfCenteredMode_FunctionParams* __Params)
	{
		__Params->__Result = (byte)GetSelfCenteredMode();
	}

	protected unsafe static void __CPPCALL_GetSelfCenteredTimeDilation_Implementation(__GetSelfCenteredTimeDilation_FunctionParams* __Params)
	{
		__Params->__Result = GetSelfCenteredTimeDilation();
	}

	protected unsafe static void __CPPCALL_GetInverseSelfCenteredTimeDilation_Implementation(__GetInverseSelfCenteredTimeDilation_FunctionParams* __Params)
	{
		__Params->__Result = GetInverseSelfCenteredTimeDilation();
	}

	protected unsafe static void __CPPCALL_SetPlanarReflectionShowPlayers_Implementation(__SetPlanarReflectionShowPlayers_FunctionParams* __Params)
	{
		SetPlanarReflectionShowPlayers(BuiltinUtils.GetOrCreateUObjectByNativePointer<UPlanarReflectionComponent>(__Params->comp));
	}

	protected unsafe static void __CPPCALL_SetCharacterDirectlySightLockEnableState_Implementation(__SetCharacterDirectlySightLockEnableState_FunctionParams* __Params)
	{
		SetCharacterDirectlySightLockEnableState(__Params->id, __Params->bEnable);
	}

	protected unsafe static void __CPPCALL_SetCharacterSightLockBoneLimit_Implementation(__SetCharacterSightLockBoneLimit_FunctionParams* __Params)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		SetCharacterSightLockBoneLimit(__Params->id, __Params->yawMin, __Params->yawMax, __Params->pitchMin, __Params->pitchMax, __Params->assistLimit, __Params->sightDirectInSightBone, __Params->upAxisInSightBone);
	}

	protected unsafe static void __CPPCALL_RestoreSightLockBoneLimit_Implementation(__RestoreSightLockBoneLimit_FunctionParams* __Params)
	{
		RestoreSightLockBoneLimit(__Params->id);
	}

	protected unsafe static void __CPPCALL_GetCharacterMovementModeInfo_Implementation(__GetCharacterMovementModeInfo_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetCharacterMovementModeInfo(__Params->id));
	}

	protected unsafe static void __CPPCALL_GetCharacterMovementStateInfo_Implementation(__GetCharacterMovementStateInfo_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetCharacterMovementStateInfo(__Params->id));
	}

	protected unsafe static void __CPPCALL_GetVehicleMovementModeInfo_Implementation(__GetVehicleMovementModeInfo_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetVehicleMovementModeInfo(__Params->id));
	}

	protected unsafe static void __CPPCALL_GetVehicleMovementStateInfo_Implementation(__GetVehicleMovementStateInfo_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetVehicleMovementStateInfo(__Params->id));
	}
}
