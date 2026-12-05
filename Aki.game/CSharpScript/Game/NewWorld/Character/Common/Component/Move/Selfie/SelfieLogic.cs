using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Role.Common.ABP_Gameplay;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using AkiClient.Game.Aki.Character.Role.Common.Data.Structure;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move.Selfie;

public class SelfieLogic
{
	public const string SELFIE_MONTAGE_DT_PATH = "/Game/Aki/Character/Role/Common/Data/DT/DT_SelfieMontageConfig.DT_SelfieMontageConfig";

	[StaticVariableRuleIgnore]
	private static readonly int SELFIE_TAG_ID = GameplayTagDefine.EGameplayTagId["角色.Common.地区运动状态.自拍"];

	[StaticVariableRuleIgnore]
	private static readonly int SELFIE_FORBID_CLIMB_TAG_ID = GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止攀爬"];

	[StaticVariableRuleIgnore]
	public static readonly FName SELFIE_ABP_CLASS_NAME = new FName("ABP_BaseRole_Gameplay_Selfie_C");

	private const float SELFIE_DEBUG_ARROW_LENGTH = 100f;

	private const float SELFIE_DEBUG_ARROW_SIZE = 20f;

	private const float SELFIE_DEBUG_ARROW_THICKNESS = 2f;

	private const float SELFIE_DEBUG_IK_SPHERE_RADIUS = 4f;

	private const int SELFIE_DEBUG_IK_SPHERE_SEGMENTS = 6;

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor SelfieDebugSightColor = new FLinearColor(1f, 0f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor SelfieDebugCameraColor = new FLinearColor(0f, 1f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor SelfieDebugIkColor = new FLinearColor(0f, 0f, 1f, 1f);

	private Entity? Entity;

	private BaseMoveComponent? MoveComp;

	private CharacterAnimationComponent? AnimComp;

	private BaseTagComponent? TagComp;

	private readonly IkTarget LeftHandIkTarget = new IkTarget();

	private readonly FIKTarget LeftHandIkTargetUe = new FIKTarget();

	private readonly Transform RootTransform = Transform.Create();

	private readonly Vector HandWorldTarget = Vector.Create();

	private readonly bool DebugDraw;

	private readonly bool DebugDrawIk;

	private readonly Vector DebugSightDir = Vector.Create();

	private readonly Vector DebugArrowStart = Vector.Create();

	private readonly Vector DebugArrowEnd = Vector.Create();

	private bool InState;

	private bool LastEnableSightDirect;

	private SelfieSightLimitSnapshot? LastSightLimit;

	private bool HadSelfieTag;

	private bool HadForbiddenClimbTag;

	private bool HasOverrideMoveSpeed;

	private readonly Dictionary<ESelfieMontageType, SelfieMontageSlot> MontageSlots = new Dictionary<ESelfieMontageType, SelfieMontageSlot>();

	private string MontageCachePath = "";

	private bool MontageCacheInited;

	private readonly Dictionary<int, SelfieMontageData> UpperPerformMontageMap = new Dictionary<int, SelfieMontageData>();

	private readonly Dictionary<int, SelfieMontageData> FacePerformMontageMap = new Dictionary<int, SelfieMontageData>();

	public bool EnterSelfie(Entity entity, float[] pitchLimit, float[] yawLimit, float moveSpeed)
	{
		if (InState)
		{
			LeaveSelfie();
		}
		InitComponents(entity);
		if (MoveComp == null || AnimComp == null || TagComp == null)
		{
			Log.Instance.Warn((ELogModule)228, (ELogAuthor)104, "[Selfie] Enter 组件无效", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)entity).Id)));
			ClearComponents();
			return false;
		}
		InState = true;
		SaveState();
		AnimComp.EnableSelfieSight();
		ApplyEnterState(pitchLimit, yawLimit, moveSpeed);
		Log.Instance.Info((ELogModule)228, (ELogAuthor)104, "[Selfie] Enter", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)entity).Id)));
		return true;
	}

	public void LeaveSelfie()
	{
		if (!InState)
		{
			ClearComponents();
			return;
		}
		CancelAllMontageSlots();
		ClearLeftHandIk();
		AnimComp?.DisableSelfieSight();
		RestoreState();
		InState = false;
		Log instance = Log.Instance;
		(string, object) reference = ("EntityId", ((ObjectBase)(Entity?)).Id ?? 0);
		instance.Info((ELogModule)228, (ELogAuthor)104, "[Selfie] Leave", new ReadOnlySpan<(string, object)>(in reference));
		ClearComponents();
	}

	public bool IsInSelfie()
	{
		return InState;
	}

	public void UpdateSelfieSightLimit(float[] pitchLimit, float[] yawLimit)
	{
		if (InState && AnimComp != null && LastSightLimit != null)
		{
			ApplySelfieSightLimit(pitchLimit, yawLimit);
		}
	}

	public void SetSightByCameraLocation(Vector cameraWorldLocation)
	{
		if (InState)
		{
			AnimComp?.SetSelfieCameraWorldLocation(cameraWorldLocation);
			if (DebugDraw)
			{
				DrawSightDebug(cameraWorldLocation);
			}
		}
	}

	public void SetLeftHandIkByCameraPose(Vector ikPointWorldLocation, Quat handWorldRotation, float cameraPitchInGravity)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		if (!InState)
		{
			return;
		}
		UAnimInstance? obj = AnimComp?.MainAnimInstance;
		UAnimInstance? obj2 = ((obj is UKuroAnimInstanceChar) ? obj : null);
		UAbpLogicParams val = ((obj2 != null) ? ((UKuroAnimInstanceChar)obj2).LogicParams : null);
		CharacterAnimationComponent? animComp = AnimComp;
		object obj3;
		if (animComp == null)
		{
			obj3 = null;
		}
		else
		{
			TsBaseCharacter? actor = animComp.Actor;
			obj3 = ((actor != null) ? ((ACharacter)actor).Mesh : null);
		}
		USkeletalMeshComponent val2 = (USkeletalMeshComponent)obj3;
		if (obj2 != null && val != null && val2 != null)
		{
			Transform rootTransform = RootTransform;
			FTransformDouble val3 = ((USceneComponent)val2).D_GetSocketTransform(CharacterNameDefines.Instance.ROOT, (ERelativeTransformSpace)0);
			rootTransform.FromUeTransform(ref val3);
			HandWorldTarget.DeepCopy(ikPointWorldLocation);
			RootTransform.InverseTransformPosition(HandWorldTarget, LeftHandIkTarget.Location);
			RootTransform.InverseTransformRotation(handWorldRotation, LeftHandIkTarget.Rotation);
			LeftHandIkTargetUe.Location = LeftHandIkTarget.Location.ToUeVectorOld();
			LeftHandIkTargetUe.Rotation = LeftHandIkTarget.Rotation.ToUeQuat();
			LeftHandIkTargetUe.Alpha = 1f;
			val.LeftHandIKTargetCS = LeftHandIkTargetUe;
			val.SelfiePhotoArmAngle = 0f - cameraPitchInGravity;
			if (DebugDrawIk)
			{
				UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, ikPointWorldLocation.ToUeVector(false), 4f, 6, (Nullable)SelfieDebugIkColor, 0f, 2f);
				RootTransform.TransformPosition(LeftHandIkTarget.Location, HandWorldTarget);
				UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, ikPointWorldLocation.ToUeVector(false), 4f, 6, (Nullable)new FLinearColor(0f, 1f, 1f, 1f), 0f, 2f);
			}
		}
	}

	public void ClearLeftHandIk()
	{
		UAnimInstance? obj = AnimComp?.MainAnimInstance;
		UAnimInstance? obj2 = ((obj is UKuroAnimInstanceChar) ? obj : null);
		UAbpLogicParams val = ((obj2 != null) ? ((UKuroAnimInstanceChar)obj2).LogicParams : null);
		if (val != null)
		{
			LeftHandIkTarget.Alpha = 0.0;
			LeftHandIkTargetUe.Alpha = 0f;
			val.LeftHandIKTargetCS = LeftHandIkTargetUe;
		}
	}

	public void ClearSight()
	{
		AnimComp?.ClearSelfieCameraWorldLocation();
	}

	public bool PlaySelfieMontageByConfigId(int configId, ESelfieMontageType montageType, string dtPath = "/Game/Aki/Character/Role/Common/Data/DT/DT_SelfieMontageConfig.DT_SelfieMontageConfig")
	{
		if (!InState || Entity == null)
		{
			Log.Instance.Warn((ELogModule)228, (ELogAuthor)104, "[Selfie] 未进入自拍，跳过播放蒙太奇", new ReadOnlySpan<(string, object)>(("ConfigId", (object)configId)));
			return false;
		}
		SelfieMontageData selfieMontageConfig = GetSelfieMontageConfig(configId, montageType, dtPath);
		if (selfieMontageConfig == null)
		{
			Log.Instance.Error((ELogModule)228, (ELogAuthor)104, "[Selfie] 蒙太奇配置不存在", new ReadOnlySpan<(string, object)>(("ConfigId", (object)configId)));
			return false;
		}
		TSoftObjectPtr<UAnimMontage>? montageRef = selfieMontageConfig.MontageRef;
		string montagePath = ((montageRef != null) ? ((FSoftObjectPtr)montageRef).ToAssetPathName() : null);
		if (string.IsNullOrEmpty(montagePath))
		{
			Log.Instance.Error((ELogModule)228, (ELogAuthor)104, "[Selfie] 蒙太奇软引用为空", new ReadOnlySpan<(string, object)>(("ConfigId", (object)configId)));
			return false;
		}
		SelfieMontageSlot slot = GetOrCreateMontageSlot(montageType);
		CancelMontageSlot(slot);
		slot.ConfigId = configId;
		slot.DataTablePath = dtPath;
		int montageToken = ++slot.Token;
		ResourceSystem.Instance.LoadAsync<UAnimMontage>(montagePath, (Action<UAnimMontage, string>)((UAnimMontage? montage, string _) =>
		{
			if (InState && montageToken == slot.Token)
			{
				if (montage == null || !((UnrealObject)montage).IsValid())
				{
					Log.Instance.Error((ELogModule)228, (ELogAuthor)104, "[Selfie] 蒙太奇加载失败", new ReadOnlySpan<(string, object)>(("path", (object)montagePath)));
					slot.Clear();
				}
				else
				{
					UAnimInstance gameplayAnimInstance = GetGameplayAnimInstance();
					if (gameplayAnimInstance == null)
					{
						Log instance = Log.Instance;
						(string, object) reference = ("EntityId", ((ObjectBase)(Entity?)).Id ?? 0);
						instance.Error((ELogModule)228, (ELogAuthor)104, "[Selfie] 获取 GameplayABP 实例失败", new ReadOnlySpan<(string, object)>(in reference));
						slot.Clear();
					}
					else if (gameplayAnimInstance.Montage_Play(montage, 1f, (EMontagePlayReturnType)0, 0f, false) <= 0f)
					{
						Log.Instance.Error((ELogModule)228, (ELogAuthor)104, "[Selfie] 蒙太奇播放失败", new ReadOnlySpan<(string, object)>(("path", (object)montagePath)));
						slot.Clear();
					}
					else
					{
						slot.Montage = montage;
						slot.AnimInstance = gameplayAnimInstance;
					}
				}
			}
		}), 100, "js_undefined");
		return true;
	}

	public SelfieMontageData? GetSelfieMontageConfig(int configId, ESelfieMontageType montageType, string dtPath = "/Game/Aki/Character/Role/Common/Data/DT/DT_SelfieMontageConfig.DT_SelfieMontageConfig")
	{
		if (!EnsureSelfieMontageCache(dtPath))
		{
			return null;
		}
		Dictionary<int, SelfieMontageData> selfieMontageMap = GetSelfieMontageMap(montageType);
		if (selfieMontageMap == null)
		{
			return null;
		}
		selfieMontageMap.TryGetValue(configId, out var value);
		return value;
	}

	public bool CancelSelfieMontageByConfigId(int configId, ESelfieMontageType montageType, string dtPath = "/Game/Aki/Character/Role/Common/Data/DT/DT_SelfieMontageConfig.DT_SelfieMontageConfig", float blendOutTime = -1f)
	{
		if (!MontageSlots.TryGetValue(montageType, out SelfieMontageSlot value) || !value.IsCurrent(configId, dtPath))
		{
			Log.Instance.Warn((ELogModule)228, (ELogAuthor)104, "[Selfie] 取消的蒙太奇不是当前播放目标", new ReadOnlySpan<(string, object)>(("ConfigId", (object)configId)));
			return false;
		}
		CancelMontageSlot(value, blendOutTime);
		return true;
	}

	public bool CancelSelfieMontageByType(ESelfieMontageType montageType, float blendOutTime = -1f)
	{
		if (!MontageSlots.TryGetValue(montageType, out SelfieMontageSlot value))
		{
			return true;
		}
		CancelMontageSlot(value, blendOutTime);
		return true;
	}

	private SelfieMontageSlot GetOrCreateMontageSlot(ESelfieMontageType montageType)
	{
		if (!MontageSlots.TryGetValue(montageType, out SelfieMontageSlot value))
		{
			value = new SelfieMontageSlot();
			MontageSlots[montageType] = value;
		}
		return value;
	}

	private void CancelMontageSlot(SelfieMontageSlot slot, float blendOutTime = -1f)
	{
		slot.Token++;
		UAnimInstance animInstance = slot.AnimInstance;
		UAnimMontage montage = slot.Montage;
		if (montage != null && ((UnrealObject)montage).IsValid())
		{
			if (animInstance != null && ((UnrealObject)animInstance).IsValid())
			{
				blendOutTime = ((blendOutTime < 0f) ? montage.BlendOut.BlendTime : blendOutTime);
				animInstance.Montage_Stop(blendOutTime, montage);
			}
			else
			{
				Log.Instance.Warn((ELogModule)228, (ELogAuthor)104, "[Selfie] GameplayABP 实例已失效，蒙太奇可能未正常停止", new ReadOnlySpan<(string, object)>(("ConfigId", (object)slot.ConfigId)));
			}
		}
		slot.Clear();
	}

	private void CancelAllMontageSlots(float blendOutTime = -1f)
	{
		foreach (SelfieMontageSlot value in MontageSlots.Values)
		{
			CancelMontageSlot(value, blendOutTime);
		}
	}

	public void Dispose()
	{
		LeaveSelfie();
	}

	private void ApplyEnterState(float[] pitchLimit, float[] yawLimit, float moveSpeed)
	{
		if (!HadSelfieTag)
		{
			TagComp?.AddTag(SELFIE_TAG_ID);
		}
		AnimComp.EnableSightDirect = true;
		ApplySelfieSightLimit(pitchLimit, yawLimit);
		ApplySelfieClimbForbidden();
		ApplySelfieMoveSpeed(moveSpeed);
	}

	private void RestoreState()
	{
		if (MoveComp?.ActorComp?.Owner != null)
		{
			RestoreSelfieMoveSpeed();
		}
		RestoreSelfieClimbForbidden();
		if (!HadSelfieTag)
		{
			TagComp?.RemoveTag(SELFIE_TAG_ID);
		}
		if (AnimComp != null)
		{
			AnimComp.EnableSightDirect = LastEnableSightDirect;
			LastSightLimit?.Restore(AnimComp);
		}
	}

	private void InitComponents(Entity entity)
	{
		Entity = entity;
		MoveComp = entity.GetComponent<BaseMoveComponent>();
		AnimComp = entity.GetComponent<CharacterAnimationComponent>();
		TagComp = entity.GetComponent<BaseTagComponent>();
	}

	private void SaveState()
	{
		LastEnableSightDirect = AnimComp?.EnableSightDirect ?? false;
		LastSightLimit = ((AnimComp != null) ? new SelfieSightLimitSnapshot(AnimComp) : null);
		HadSelfieTag = TagComp?.HasTag(SELFIE_TAG_ID) ?? false;
		HadForbiddenClimbTag = TagComp?.HasTag(SELFIE_FORBID_CLIMB_TAG_ID) ?? false;
	}

	private bool EnsureSelfieMontageCache(string dtPath)
	{
		if (MontageCacheInited && MontageCachePath == dtPath)
		{
			return true;
		}
		UDataTable val = ResourceSystem.Instance.Load<UDataTable>(dtPath, "js_undefined");
		if (val == null)
		{
			Log.Instance.Error((ELogModule)228, (ELogAuthor)104, "[Selfie] 蒙太奇配置表加载失败", new ReadOnlySpan<(string, object)>(("path", (object)dtPath)));
			return false;
		}
		UpperPerformMontageMap.Clear();
		FacePerformMontageMap.Clear();
		foreach (SSelfieMontage item in DataTableUtil.GetDataTableAllRowFromTable<SSelfieMontage>(val))
		{
			CacheSelfieMontageRow(item);
		}
		MontageCachePath = dtPath;
		MontageCacheInited = true;
		return true;
	}

	private void CacheSelfieMontageRow(SSelfieMontage row)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, SelfieMontageData> selfieMontageMap = GetSelfieMontageMap(TEnumAsByte<ESelfieMontageType>.op_Implicit(row.MontageType));
		if (selfieMontageMap == null)
		{
			Log.Instance.Warn((ELogModule)228, (ELogAuthor)104, "[Selfie] 未支持的自拍蒙太奇类型", new ReadOnlySpan<(string, object)>(("MontageType", (object)row.MontageType)));
			return;
		}
		if (selfieMontageMap.ContainsKey(row.ConfigId))
		{
			Log.Instance.Warn((ELogModule)228, (ELogAuthor)104, "[Selfie] 重复的自拍蒙太奇配置", new ReadOnlySpan<(string, object)>(("ConfigId", (object)row.ConfigId)));
		}
		selfieMontageMap[row.ConfigId] = new SelfieMontageData(row);
	}

	private Dictionary<int, SelfieMontageData>? GetSelfieMontageMap(ESelfieMontageType montageType)
	{
		return montageType switch
		{
			ESelfieMontageType.UpperPerform => UpperPerformMontageMap, 
			ESelfieMontageType.FacePerform => FacePerformMontageMap, 
			_ => null, 
		};
	}

	private void ApplySelfieSightLimit(float[] pitchLimit, float[] yawLimit)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if (AnimComp == null || LastSightLimit == null)
		{
			return;
		}
		CharacterAnimationComponent? animComp = AnimComp;
		object obj;
		if (animComp == null)
		{
			obj = null;
		}
		else
		{
			TsBaseCharacter? actor = animComp.Actor;
			if (actor == null)
			{
				obj = null;
			}
			else
			{
				USkeletalMeshComponent mesh = ((ACharacter)actor).Mesh;
				obj = ((mesh != null) ? mesh.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_GAMEPLAY) : null);
			}
		}
		UAnimInstance val = (UAnimInstance)obj;
		if (val == null || !UKuroStaticLibrary.IsObjectClassByName((UObject)(object)val, SELFIE_ABP_CLASS_NAME))
		{
			LastSightLimit.ApplyLimit(AnimComp, pitchLimit, yawLimit, null, null);
		}
		else
		{
			LastSightLimit.ApplyLimit(AnimComp, pitchLimit, yawLimit, (val as ABP_BaseRole_Gameplay_Selfie_C).SightDirectInSightBone, (val as ABP_BaseRole_Gameplay_Selfie_C).UpAxisInSightBone);
		}
	}

	private void ApplySelfieMoveSpeed(float moveSpeed)
	{
		if (!(moveSpeed <= 0f) && MoveComp != null)
		{
			HasOverrideMoveSpeed = true;
			MoveComp.SetOverrideMaxSpeed(moveSpeed);
		}
	}

	private void RestoreSelfieMoveSpeed()
	{
		if (HasOverrideMoveSpeed)
		{
			HasOverrideMoveSpeed = false;
			if (MoveComp != null)
			{
				MoveComp.ResetOverrideMaxSpeed();
				BaseMoveComponent? moveComp = MoveComp;
				Entity? entity = Entity;
				moveComp.ResetMaxSpeed((entity == null) ? ((ECharMoveState?)null) : entity.GetComponent<BaseUnifiedStateComponent>()?.MoveState);
			}
		}
	}

	private void ApplySelfieClimbForbidden()
	{
		if (!HadForbiddenClimbTag)
		{
			TagComp?.AddTag(SELFIE_FORBID_CLIMB_TAG_ID);
		}
	}

	private void RestoreSelfieClimbForbidden()
	{
		if (!HadForbiddenClimbTag)
		{
			TagComp?.RemoveTag(SELFIE_FORBID_CLIMB_TAG_ID);
		}
	}

	private UAnimInstance? GetGameplayAnimInstance()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent? animComp = AnimComp;
		if (animComp == null)
		{
			return null;
		}
		TsBaseCharacter? actor = animComp.Actor;
		if (actor == null)
		{
			return null;
		}
		USkeletalMeshComponent mesh = ((ACharacter)actor).Mesh;
		if (mesh == null)
		{
			return null;
		}
		return mesh.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_GAMEPLAY);
	}

	private void ClearComponents()
	{
		Entity = null;
		MoveComp = null;
		AnimComp = null;
		TagComp = null;
		LastSightLimit = null;
		HadSelfieTag = false;
		HadForbiddenClimbTag = false;
		HasOverrideMoveSpeed = false;
		MontageSlots.Clear();
	}

	private void DrawSightDebug(Vector cameraWorldLocation)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent? animComp = AnimComp;
		object obj;
		if (animComp == null)
		{
			obj = null;
		}
		else
		{
			TsBaseCharacter? actor = animComp.Actor;
			obj = ((actor != null) ? ((ACharacter)actor).Mesh : null);
		}
		USkeletalMeshComponent val = (USkeletalMeshComponent)obj;
		UWorld world = GlobalData.World;
		if (val != null && world != null)
		{
			Vector debugArrowStart = DebugArrowStart;
			FVectorDouble val2 = ((USceneComponent)val).D_GetSocketLocation(CharacterNameDefines.Instance.BIP_001_HEAD);
			debugArrowStart.FromUeVector(ref val2);
			AnimComp.GetWorldSightDirect(DebugSightDir);
			DebugSightDir.MultiplyEqual(100.0);
			DebugArrowStart.Addition(DebugSightDir, DebugArrowEnd);
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)world, DebugArrowStart.ToUeVector(false), DebugArrowEnd.ToUeVector(false), 20f, SelfieDebugSightColor, 0f, 2f);
			cameraWorldLocation.Subtraction(DebugArrowStart, DebugSightDir);
			DebugSightDir.Normalize(9.99999993922529E-09);
			DebugSightDir.MultiplyEqual(100.0);
			DebugArrowStart.Addition(DebugSightDir, DebugArrowEnd);
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)world, DebugArrowStart.ToUeVector(false), DebugArrowEnd.ToUeVector(false), 20f, SelfieDebugCameraColor, 0f, 2f);
		}
	}

	public SelfieLogic()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
	}

	static SelfieLogic()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
	}
}
