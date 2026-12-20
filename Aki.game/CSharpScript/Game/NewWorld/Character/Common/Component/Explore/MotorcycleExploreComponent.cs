using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Data.Fight.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

public class MotorcycleExploreComponent : BaseExploreComponent, IStaticVariableResetter
{
	private static int _defaultStateTagId;

	private const float BATCH_PULL_COLLECTION_MAX_RADIUS = 5000f;

	private const int BATCH_PULL_COLLECTION_MAX_COUNT = 15;

	private const long DEFAULT_PULL_COLLECTION_BUFF_ID = 640003034L;

	public static bool TraceDebug;

	protected BaseVehiclePerformComponent? VehiclePerformComponent;

	private readonly InteractionTargetSelector TargetSelector = new InteractionTargetSelector();

	private readonly List<EntityHandle> TmpHandles = new List<EntityHandle>();

	private bool LevelEventHighlightingSkill;

	private RouletteListDataMotor? RouletteListDataMotor;

	public bool DetectedTargetLegalOnceFlag = true;

	private readonly HashSet<int> CurrentActiveSkillId = new HashSet<int>();

	private int? EjectInterruptingSkillId;

	private int DriverEntityId;

	private int PlayerId;

	private readonly MotorcyclePlatformRotationDriver PlatformRotationDriver = new MotorcyclePlatformRotationDriver();

	private GrapplingHookPointComponent? PullingTargetInternal;

	protected int? PullingTargetEntityId;

	public GrapplingHookPointComponent? SimulatePullingTarget;

	private int? BatchCollectRangeEffectHandleId;

	private string? BatchCollectRangeEffectPath;

	protected float AutoDetectDistance;

	protected float AutoDetectInterval = 0.5f;

	protected List<int> DisableAutoDetectTags = new List<int>();

	protected float LastAutoDetectTimeStamp;

	public GrapplingHookPointComponent? PullingTarget
	{
		get
		{
			BaseActorComponent? actorComponent = ActorComponent;
			if (actorComponent == null || !actorComponent.IsAutonomousProxy)
			{
				if (SimulatePullingTarget != null && !((EntityComponent)SimulatePullingTarget).Valid)
				{
					Log.Instance.Warn((ELogModule)246, (ELogAuthor)80, LogKey + "获取SimulatePullingTarget时钩锁点实体已失效, 重置为undefined", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
					SimulatePullingTarget = null;
				}
				return SimulatePullingTarget;
			}
			if (PullingTargetInternal != null && !((EntityComponent)PullingTargetInternal).Valid)
			{
				Log.Instance.Warn((ELogModule)246, (ELogAuthor)80, LogKey + "获取PullingTarget时钩锁点实体已失效, 重置为undefined", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
				PullingTargetInternal = null;
			}
			return PullingTargetInternal;
		}
		set
		{
			GrapplingHookPointComponent? pullingTargetInternal = PullingTargetInternal;
			if (pullingTargetInternal != null && ((EntityComponent)pullingTargetInternal).Valid && value != PullingTargetInternal)
			{
				PullingTargetInternal.ChangeHookPointState(EHookPointState.Normal);
			}
			PullingTargetInternal = value;
			PullingTargetEntityId = ((value != null) ? new int?(((ObjectBase)((EntityComponent)value).Entity).Id) : ((int?)null));
		}
	}

	public override Type[] Dependencies
	{
		get
		{
			Type[] array = EntityComponentConstant.GetComponentDependencies(typeof(BaseExploreComponent)) ?? Array.Empty<Type>();
			int num = 0;
			Type[] array2 = new Type[1 + array.Length];
			ReadOnlySpan<Type> readOnlySpan = new ReadOnlySpan<Type>(array);
			readOnlySpan.CopyTo(new Span<Type>(array2).Slice(num, readOnlySpan.Length));
			num += readOnlySpan.Length;
			array2[num] = typeof(BaseVehiclePerformComponent);
			return array2;
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	static MotorcycleExploreComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		TraceDebug = false;
		_defaultStateTagId = GameplayTagDefine.EGameplayTagId["关卡.Common.状态.常态"];
	}

	public static void ResetStaticDefaultValue()
	{
		TraceDebug = false;
		_defaultStateTagId = 0;
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		((EntityComponent)this).OnInitData(args);
		AutoDetectDistance = ConfigCommonParamById.GetIntConfig("MotorcycleAutoDetectDistance").GetValueOrDefault();
		AutoDetectInterval = ConfigCommonParamById.GetFloatConfig("MotorcycleAutoDetectInterval") ?? 0.5f;
		IReadOnlyList<string> stringArrayConfig = ConfigCommonParamById.GetStringArrayConfig("DisableFollowShooterAutoDetectedAwakeTags");
		if (stringArrayConfig != null && stringArrayConfig.Count > 0)
		{
			foreach (string item in stringArrayConfig)
			{
				DisableAutoDetectTags.Add(GameplayTagUtils.GetTagIdByName(item));
			}
		}
		PlayerId = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>()?.GetPlayerId() ?? 0;
		BatchCollectRangeEffectPath = ConfigCommonParamById.GetStringConfig("MotorcycleBatchPullRangeEffectPath");
		return true;
	}

	protected override bool OnStart()
	{
		base.OnStart();
		LogKey = "(摩托车)探索组件";
		TargetSelector.InitForMotorcycle(this);
		RouletteListDataMotor = (RouletteModel.Instance.RouletteListDataMap.TryGetValue(ERouletteType.Motor, out RouletteListDataBase value) ? (value as RouletteListDataMotor) : null);
		EventSystem.Instance.AddWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenEntered, OnVehicleBeenEntered);
		EventSystem.Instance.AddWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenLeaved, OnVehicleBeenLeaved);
		VehiclePerformComponent = ((EntityComponent)this).Entity.GetComponent<BaseVehiclePerformComponent>();
		if (VehiclePerformComponent?.Driver != null && (object)VehiclePerformComponent.Driver == SceneTeamModel.Instance.GetCurrentEntity?.Entity)
		{
			OnExploreComponentEnable("(摩托车)探索组件OnStart时驾驶位为主控角色");
		}
		EventSystem.Instance.AddWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.CharBeforeSkillWithTarget, OnBeforeSkill);
		return true;
	}

	protected override bool OnEnd()
	{
		base.OnEnd();
		CancelInteraction();
		EventSystem.Instance.RemoveWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenEntered, OnVehicleBeenEntered);
		EventSystem.Instance.RemoveWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenLeaved, OnVehicleBeenLeaved);
		OnExploreComponentDisable("OnEnd");
		foreach (int item in CurrentActiveSkillId)
		{
			SkillComponent?.EndSkill(item, "(摩托车)探索组件OnEnd");
		}
		EventSystem.Instance.RemoveWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.CharBeforeSkillWithTarget, OnBeforeSkill);
		return true;
	}

	protected override bool OnExploreComponentEnable(string reason)
	{
		if (!base.OnExploreComponentEnable(reason))
		{
			return false;
		}
		EventSystem.Instance.Add<int>(EEventName.ChangeVisionSkillByTab, OnChangeExploreVisionSkillByTab);
		EventSystem.Instance.AddWithTarget<int, int>(((EntityComponent)this).Entity, EEventName.OnSkillEnd, OnSkillEnd);
		EventSystem.Instance.AddWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OnCharUseSkill);
		EventSystem.Instance.AddWithTarget<int, int>(((EntityComponent)this).Entity, EEventName.CharBeforeInterruptWithTarget, OnBeforeInterruptWithTarget);
		EventSystem.Instance.Add<int, int>(EEventName.CharInterruptSkill, OnFixHookSkillInterrupt);
		RouletteListDataMotor?.ChangeRouletteActivateStatus(bActive: true);
		return true;
	}

	protected override bool OnExploreComponentDisable(string reason)
	{
		if (!base.OnExploreComponentDisable(reason))
		{
			return false;
		}
		CancelInteraction();
		EventSystem.Instance.Remove<int>(EEventName.ChangeVisionSkillByTab, OnChangeExploreVisionSkillByTab);
		EventSystem.Instance.RemoveWithTarget<int, int>(((EntityComponent)this).Entity, EEventName.OnSkillEnd, OnSkillEnd);
		EventSystem.Instance.RemoveWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OnCharUseSkill);
		EventSystem.Instance.RemoveWithTarget<int, int>(((EntityComponent)this).Entity, EEventName.CharBeforeInterruptWithTarget, OnBeforeInterruptWithTarget);
		EventSystem.Instance.Remove<int, int>(EEventName.CharInterruptSkill, OnFixHookSkillInterrupt);
		EjectInterruptingSkillId = null;
		RouletteListDataMotor?.ChangeRouletteActivateStatus(bActive: false);
		PlatformRotationDriver.End();
		return true;
	}

	protected override void OnExploreComponentTick(float delta)
	{
		TryDetectFollowShooterAutoEnable();
		TryDetectHookPoint();
		if (IsLockingTarget)
		{
			GrapplingHookPointComponent? focusTarget = FocusTarget;
			if (focusTarget == null || !((EntityComponent)focusTarget).Valid)
			{
				CancelLockTarget("FocusTarget is Invalid", resetFocusTarget: true);
			}
		}
		PlatformRotationDriver.Tick(delta);
	}

	public override bool CheckAllowLevelEventHighlightSkill()
	{
		return !IsLockingTarget;
	}

	public override void OnLevelEventHighlightSkillUpdate(bool enabled)
	{
		LevelEventHighlightingSkill = enabled;
		int? currentIconTagId = CurrentIconTagId;
		int? currentIconHighlightTagId = CurrentIconHighlightTagId;
		if (enabled)
		{
			if (currentIconTagId.HasValue && currentIconTagId.GetValueOrDefault() != 0 && TagComponent.HasTag(currentIconTagId.Value))
			{
				TagComponent.RemoveTag(currentIconTagId.Value);
			}
			if (currentIconHighlightTagId.HasValue && currentIconHighlightTagId.GetValueOrDefault() != 0 && TagComponent.HasTag(currentIconHighlightTagId.Value))
			{
				TagComponent.RemoveTag(currentIconHighlightTagId.Value);
			}
		}
		else
		{
			if (currentIconTagId.HasValue && currentIconTagId.GetValueOrDefault() != 0 && !TagComponent.HasTag(currentIconTagId.Value))
			{
				TagComponent.AddTag(currentIconTagId.Value);
			}
			if (currentIconHighlightTagId.HasValue && currentIconHighlightTagId.GetValueOrDefault() != 0 && !TagComponent.HasTag(currentIconHighlightTagId.Value))
			{
				TagComponent.AddTag(currentIconHighlightTagId.Value);
			}
		}
	}

	public int GetSkillIdByCurrentTarget()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Invalid comparison between Unknown and I4
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected I4, but got Unknown
		int highlightSkillId = GetHighlightSkillId();
		if (highlightSkillId != 0)
		{
			return highlightSkillId;
		}
		if (!FocusTargetLegal || FocusTarget == null)
		{
			return 0;
		}
		if (!IsLockingTarget && (CharacterExploreModel.Instance.MotorcycleHookDetectRestriction.IsDisabled() || IsFocusTypeDisabled()))
		{
			return 0;
		}
		IHookInteractType? hookInteractConfig = FocusTarget.GetHookInteractConfig();
		Nullable val = ((hookInteractConfig != null) ? new Nullable(hookInteractConfig.Type) : ((Nullable)null));
		if (val.HasValue)
		{
			EHookInteractType valueOrDefault = val.GetValueOrDefault();
			if ((int)valueOrDefault == 3)
			{
				return 10001035;
			}
			switch (valueOrDefault - 10)
			{
			case 4:
				return 10001006;
			case 0:
				return 10001029;
			case 2:
				return 10001028;
			case 6:
				return 10002001;
			}
		}
		return 10001027;
	}

	public bool TryPullCollection()
	{
		GrapplingHookPointComponent pullingTarget = PullingTarget;
		if (pullingTarget == null || !((EntityComponent)pullingTarget).Valid)
		{
			return false;
		}
		return PullCollection(pullingTarget);
	}

	private bool PullCollection(GrapplingHookPointComponent mainHook)
	{
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Invalid comparison between Unknown and I4
		WorldEntity playerEntity = SceneTeamModel.Instance.GetCurrentEntity.Entity;
		List<long> list = null;
		if (mainHook.AllowBatchCollect)
		{
			list = new List<long>();
			float num = ConfigCommonParamById.GetFloatConfig("MotorcycleBatchPullCollectionRadius") ?? 5000f;
			if (num > 5000f)
			{
				Log.Instance.Error((ELogModule)246, (ELogAuthor)80, "(摩托车)探索组件批量拉取采集物范围超过最大限制, 检查配置", new ReadOnlySpan<(string, object)>(("Radius", (object)num)));
			}
			int num2 = ConfigCommonParamById.GetIntConfig("MotorcycleBatchPullCollectionCount") ?? 15;
			if (num2 > 15)
			{
				Log.Instance.Error((ELogModule)246, (ELogAuthor)80, "(摩托车)探索组件批量拉取采集物数量超过最大限制, 检查配置", new ReadOnlySpan<(string, object)>(("MaxCount", (object)num2)));
			}
			CreatureModel.Instance.GetEntitiesInRangeWithLocation(mainHook.HookLocation, num, (EEntityTypeQuery)15, TmpHandles);
			foreach (EntityHandle tmpHandle in TmpHandles)
			{
				GrapplingHookPointComponent component = ((Entity)tmpHandle.Entity).GetComponent<GrapplingHookPointComponent>();
				if (component != null && (int)component.HookInteractType.GetValueOrDefault() == 14 && tmpHandle.Id != ((ObjectBase)((EntityComponent)mainHook).Entity).Id && !component.PullCollectionWithProgress)
				{
					if (list.Count >= num2)
					{
						Log.Instance.Error((ELogModule)246, (ELogAuthor)80, "(摩托车)探索组件拉取采集物失败, 数量超过限制", default(ReadOnlySpan<(string, object)>));
						break;
					}
					list.Add(component.ServerEntityId);
					if (!component.DisableCollectEffect)
					{
						BulletController.Instance.CreateBulletCustomTarget((Entity?)(object)playerEntity, "200300046", component.HookTransform);
					}
				}
			}
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		if (mainHook.PullCollectionWithProgress)
		{
			Action onCollectFailed = () =>
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("EntityConfigId", mainHook.EntityConfigId);
				buffer[1] = ("ServerEntityId", mainHook.ServerEntityId);
				instance.Error((ELogModule)246, (ELogAuthor)80, "(摩托车)探索组件拉取采集物失败, 回退采集客户端预表现的隐藏实体操作", (ReadOnlySpan<(string, object)>)buffer);
				mainHook.StopPullMove();
				LevelGeneralCommons.RollbackDestroyState(mainHook.EntityConfigId, _defaultStateTagId);
			};
			if (list != null)
			{
				RequestBatchCollect(instanceId, 0L, list);
			}
			return mainHook.StartPullMove(() =>
			{
				RequestBatchCollect(instanceId, mainHook.ServerEntityId, null, onCollectFailed);
				if (!mainHook.DisableCollectEffect)
				{
					BulletController.Instance.CreateBulletCustomTarget((Entity?)(object)playerEntity, "200300046", mainHook.HookTransform);
				}
			});
		}
		RequestBatchCollect(instanceId, mainHook.ServerEntityId, list);
		return true;
	}

	private void RequestBatchCollect(int instanceId, long mainTargetEntityId, List<long>? batchTargetEntityIds = null, Action? onCollectFailed = null)
	{
		HookLockBatchCollectRequest val = HookLockBatchCollectRequest.Create();
		val.InstId = instanceId;
		val.EntityId = mainTargetEntityId;
		if (batchTargetEntityIds != null)
		{
			val.BatchIds.AddRange((IEnumerable<long>)batchTargetEntityIds);
		}
		GrapplingHookPointComponent currentPullingTarget = PullingTarget;
		Net.Instance.Call((ERequestMessageId)22476, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			HookLockBatchCollectResponse val2 = (HookLockBatchCollectResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				Log.Instance.Error((ELogModule)246, (ELogAuthor)80, "RequestBatchCollect失败", new ReadOnlySpan<(string, object)>(("ErrorCode", (object)val2.ErrorCode)));
				if (currentPullingTarget == PullingTarget)
				{
					PullingTarget = null;
				}
				onCollectFailed?.Invoke();
			}
		}), 0);
	}

	private void CancelInteraction()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		GrapplingHookPointComponent? pullingTarget = PullingTarget;
		if (pullingTarget == null || !((EntityComponent)pullingTarget).Valid)
		{
			PullingTarget = null;
			return;
		}
		GrapplingHookPointComponent? pullingTarget2 = PullingTarget;
		if (pullingTarget2 != null && (int)pullingTarget2.GetHookInteractType().GetValueOrDefault() == 14)
		{
			PullingTarget.StopPullMove();
		}
		PullingTarget?.ChangeHookPointState(EHookPointState.Normal);
		SendHookEndRequest(PullingTarget);
		PullingTarget = null;
	}

	private void TryDetectHookPoint()
	{
		if (IsLockingTarget)
		{
			return;
		}
		if (CharacterExploreModel.Instance.MotorcycleHookDetectRestriction.IsDisabled())
		{
			if (FocusTarget != null)
			{
				ClearDetectedTarget("HookDetectDisabled");
			}
			return;
		}
		if (LevelEventHighlightingSkill)
		{
			SetFocusTarget(null);
			return;
		}
		TargetSelector.TraceDebugEnabled = TraceDebug;
		TargetSelector.DetectBestTargetForMotorcycle(CharacterExploreModel.Instance.MotorcycleHookDetectRestriction.GetEnabledTypes());
		bool flag = TargetSelector.DetectedTargetLegal && DetectedTargetLegalOnceFlag;
		GrapplingHookPointComponent detectedTarget = TargetSelector.DetectedTarget;
		if (FocusTarget != detectedTarget)
		{
			DetectedTargetLegalOnceFlag = true;
		}
		if (FocusTarget != detectedTarget || FocusTargetLegal != flag)
		{
			SetFocusTarget(detectedTarget, flag);
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", (detectedTarget == null) ? ((int?)null) : ((EntityComponent)detectedTarget).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
			instance.Info((ELogModule)246, (ELogAuthor)80, "(摩托车)探索组件锁定钩锁点", new ReadOnlySpan<(string, object)>(in reference));
		}
	}

	public override void ClearDetectedTarget(string reason)
	{
		if (!IsLockingTarget)
		{
			TargetSelector.ClearDetectionData();
			DetectedTargetLegalOnceFlag = true;
			SetFocusTarget(null);
			CurrentIconTagId = null;
			CurrentIconHighlightTagId = null;
			Log.Instance.Info((ELogModule)246, (ELogAuthor)80, "(摩托车)探索组件清理已探测钩锁目标", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
		}
	}

	private bool IsTypeDisabled(EHookInteractType hookType)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return CharacterExploreModel.Instance.MotorcycleHookDetectRestriction.IsTypeDisabled(hookType);
	}

	private bool IsFocusTypeDisabled()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = FocusTarget?.GetHookInteractType();
		if (val.HasValue)
		{
			return IsTypeDisabled(val.Value);
		}
		return false;
	}

	private void TryDetectFollowShooterAutoEnable()
	{
		if (Time.Instance.WorldTimeSeconds - (double)LastAutoDetectTimeStamp < (double)AutoDetectInterval)
		{
			return;
		}
		LastAutoDetectTimeStamp = (float)Time.Instance.WorldTimeSeconds;
		bool enable = false;
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent == null || !tagComponent.HasAnyTag(DisableAutoDetectTags))
		{
			EntityHandle? playerFollowShooter = FollowUtils.GetPlayerFollowShooter(PlayerId);
			object obj;
			if (playerFollowShooter == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = playerFollowShooter.Entity;
				obj = ((entity != null) ? ((Entity)entity).CheckGetComponent<FollowShooterComponent>() : null);
			}
			FGameplayTagContainer val = ((FollowShooterComponent)obj)?.FollowShooterConfig?.LockOnConfig.AutoDetectEnableTagContainer;
			if ((UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null || val.GameplayTags.Num() == 0)
			{
				return;
			}
			enable = TargetSelector.DetectEntityByRestrictTags(AutoDetectDistance, (EEntityTypeQuery)511, val) != null;
		}
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (component != null)
		{
			FollowUtils.SetPlayerFollowShooterEnable(component.GetPlayerId(), enable, BPEEnableFollowShooter.AutoDetectedGamePartitionObject);
		}
	}

	private void OnChangeExploreVisionSkillByTab(int id)
	{
		DetectedTargetLegalOnceFlag = false;
	}

	protected override void OnDetectedTargetChanged(GrapplingHookPointComponent? prevTarget)
	{
		if (prevTarget != null && ((EntityComponent)prevTarget).Valid && prevTarget != FocusTarget)
		{
			prevTarget.ChangeHookPointState(EHookPointState.Normal);
		}
		GrapplingHookPointComponent? focusTarget = FocusTarget;
		if (focusTarget != null && ((EntityComponent)focusTarget).Valid)
		{
			FocusTarget.ChangeHookPointState(FocusTargetLegal ? EHookPointState.Interactive : EHookPointState.NonInteractive);
		}
		if (FocusTarget != null && FocusTargetLegal)
		{
			HandleSkillIconLogic(isAdd: true, "(摩托车)探索组件当前选中的钩锁点有效");
			CreateBatchCollectRangeEffect(FocusTarget);
		}
		else
		{
			HandleSkillIconLogic(isAdd: false, "(摩托车)探索组件当前未选中点或者选中的点无效");
			DestroyBatchCollectRangeEffect("(摩托车)探索组件当前未选中点或者选中的点无效");
		}
	}

	private void CreateBatchCollectRangeEffect(GrapplingHookPointComponent target)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		DestroyBatchCollectRangeEffect("(摩托车)探索组件选中新目标时尝试移除旧目标的特效");
		if ((int)target.HookInteractType.GetValueOrDefault() == 14 && !string.IsNullOrEmpty(BatchCollectRangeEffectPath))
		{
			BatchCollectRangeEffectHandleId = EffectSystem.Instance.SpawnEffect((UObject?)(object)target.ActorComp.Owner, new Nullable(target.ActorComp.ActorTransform), BatchCollectRangeEffectPath, "[MotorcycleExploreComponent.OnDetectedTargetChanged]", new EffectContext(((ObjectBase)((EntityComponent)target).Entity).Id));
		}
	}

	private void DestroyBatchCollectRangeEffect(string reason)
	{
		int? batchCollectRangeEffectHandleId = BatchCollectRangeEffectHandleId;
		if ((batchCollectRangeEffectHandleId.HasValue && batchCollectRangeEffectHandleId.GetValueOrDefault() != 0) || 1 == 0)
		{
			EffectSystem.Instance.StopEffectById(BatchCollectRangeEffectHandleId.Value, reason, immediately: true);
			BatchCollectRangeEffectHandleId = null;
		}
	}

	private void OnBeforeSkill(int skillId, bool IsAutonomousProxy)
	{
		BaseActorComponent? actorComponent = ActorComponent;
		if (actorComponent == null || !actorComponent.IsAutonomousProxy || !MotorcycleHookDetectRestriction.MotorcycleHookSkillIds.Contains(skillId))
		{
			return;
		}
		if (skillId == 10002001)
		{
			EjectInterruptingSkillId = null;
		}
		GrapplingHookPointComponent? focusTarget = FocusTarget;
		if (focusTarget == null || !((EntityComponent)focusTarget).Valid)
		{
			Log.Instance.Warn((ELogModule)246, (ELogAuthor)80, "使用探索技能时(摩托车)探索组件当前目标为空, 请检查技能Id配置", new ReadOnlySpan<(string, object)>(("SkillId", (object)skillId)));
			return;
		}
		IsHookEndByInterrupt = false;
		SimulateInteractingTarget = null;
		SimulateInteractingTargetLocation = null;
		GrapplingHookPointComponent focusTarget2 = FocusTarget;
		focusTarget2.BeHooked(skillId);
		if (skillId == 10001006)
		{
			PullingTarget = focusTarget2;
			SendPullCollectionPush();
		}
		else
		{
			InteractingTarget = focusTarget2;
			SendHookMovePush();
		}
		CompositeExploreSkillSession.CompositeExploreSkillConfigs.TryGetValue(skillId, out ICompositeExploreSkillConfig value);
		if (value != null)
		{
			CharacterExploreModel.Instance.CompositeExploreSkillSession.TryCleanStaleCompositeSession(skillId, (ELogModule)246, "(摩托车)入口技能重新触发时检测到残留会话");
			CharacterExploreModel.Instance.CompositeExploreSkillSession.ActiveCompositeSession = new CompositeSkillSession
			{
				Config = value,
				EnterSent = true,
				CreatedTime = Time.Instance.Now
			};
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("SkillId", skillId);
			buffer[1] = ("CompositeName", value.Name);
			instance.Info((ELogModule)246, (ELogAuthor)80, "(摩托车)复合探索技能会话已创建", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			CharacterExploreModel.Instance.CompositeExploreSkillSession.TryCleanStaleCompositeSession(skillId, (ELogModule)246, "(摩托车)非入口技能触发时检测到残留会话");
		}
		SendHookTargetRequest(focusTarget2, () =>
		{
			IsHookEndByInterrupt = true;
			foreach (int motorcycleHookSkillId in MotorcycleHookDetectRestriction.MotorcycleHookSkillIds)
			{
				SkillComponent?.EndSkill(motorcycleHookSkillId, "(摩托车)探索组件请求服务器返回错误码");
			}
			Log.Instance.Error((ELogModule)246, (ELogAuthor)80, "(摩托车)探索组件请求服务器返回错误码", new ReadOnlySpan<(string, object)>(("EntityConfigId", (object)focusTarget2.EntityConfigId)));
		}, value?.Name);
		CurrentActiveSkillId.Add(skillId);
		EnsureRemoveEntityListener(skillId);
	}

	private void EnsureRemoveEntityListener(int skillId)
	{
		if (!EventSystem.Instance.Has<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnEntityRemove))
		{
			Log.Instance.Info((ELogModule)246, (ELogAuthor)80, "(摩托车)探索组件添加RemoveEntity事件监听", new ReadOnlySpan<(string, object)>(("SkillId", (object)skillId)));
			EventSystem.Instance.Add<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnEntityRemove);
		}
	}

	private void TryRemoveEntityListener(int skillId)
	{
		if (CurrentActiveSkillId.Count <= 0 && EventSystem.Instance.Has<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnEntityRemove))
		{
			Log.Instance.Info((ELogModule)246, (ELogAuthor)80, "(摩托车)探索组件移除RemoveEntity事件监听", new ReadOnlySpan<(string, object)>(("SkillId", (object)skillId)));
			EventSystem.Instance.Remove<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnEntityRemove);
		}
	}

	private void OnCharUseSkill(int entityId, int skillId, bool isAutonomousProxy)
	{
		if (skillId == 10002002 && isAutonomousProxy)
		{
			GrapplingHookPointComponent interactingTarget = InteractingTarget;
			if (interactingTarget == null || !((EntityComponent)interactingTarget).Valid)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("SkillId", skillId);
				buffer[1] = ("hasInteractingTarget", InteractingTarget != null);
				ref(string, object) reference = ref buffer[2];
				GrapplingHookPointComponent? interactingTarget2 = InteractingTarget;
				reference = ("interactingTargetValid", interactingTarget2 != null && ((EntityComponent)interactingTarget2).Valid);
				instance.Error((ELogModule)246, (ELogAuthor)101, "摩托弹射钩锁进入平台 idle 时,关联的钩锁目标失效或未缓存", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				PlatformRotationDriver.Begin(this, interactingTarget);
				CurrentActiveSkillId.Add(skillId);
				EnsureRemoveEntityListener(skillId);
			}
		}
	}

	private void OnBeforeInterruptWithTarget(int newSkillId, int interruptedSkillId)
	{
		if (interruptedSkillId == 10002001)
		{
			EjectInterruptingSkillId = newSkillId;
		}
	}

	private void OnSkillEnd(int entityId, int skillId)
	{
		BaseActorComponent? actorComponent = ActorComponent;
		if (actorComponent == null || !actorComponent.IsAutonomousProxy || (!MotorcycleHookDetectRestriction.MotorcycleHookSkillIds.Contains(skillId) && skillId != 10002002))
		{
			return;
		}
		switch (skillId)
		{
		case 10001006:
			if (PullingTarget == null)
			{
				Log.Instance.Warn((ELogModule)246, (ELogAuthor)80, "使用探索技能时(摩托车)探索组件当前目标为空, 请检查技能Id配置", new ReadOnlySpan<(string, object)>(("SkillId", (object)skillId)));
				return;
			}
			break;
		case 10002002:
			if (InteractingTarget == null)
			{
				Log.Instance.Warn((ELogModule)246, (ELogAuthor)101, "摩托脱离弹射钩锁平台时，关联探索组件当前目标为空, 请检查技能Id配置", new ReadOnlySpan<(string, object)>(("SkillId", (object)skillId)));
			}
			break;
		default:
			if (InteractingTarget == null)
			{
				Log.Instance.Warn((ELogModule)246, (ELogAuthor)80, "使用探索技能时(摩托车)探索组件当前目标为空, 请检查技能Id配置", new ReadOnlySpan<(string, object)>(("SkillId", (object)skillId)));
				return;
			}
			break;
		}
		DoSkillEnd(skillId, "OnSkillEnd");
	}

	private void DoSkillEnd(int skillId, string reason)
	{
		if (!CurrentActiveSkillId.Contains(skillId))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("SkillId", skillId);
			buffer[1] = ("Reason", reason);
			instance.Error((ELogModule)246, (ELogAuthor)80, "(摩托车)探索组件技能重复触发结束处理函数", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("SkillId", skillId);
		buffer2[1] = ("Reason", reason);
		instance2.Info((ELogModule)246, (ELogAuthor)80, "(摩托车)探索组件技能结束", (ReadOnlySpan<(string, object)>)buffer2);
		CurrentActiveSkillId.Remove(skillId);
		GrapplingHookPointComponent grapplingHookPointComponent = null;
		switch (skillId)
		{
		case 10001006:
			grapplingHookPointComponent = PullingTarget;
			PullingTarget = null;
			break;
		case 10002001:
		{
			VehicleCatapultComponent component = ((EntityComponent)this).Entity.GetComponent<VehicleCatapultComponent>();
			int num;
			if (EjectInterruptingSkillId == 10002002 && component != null && component.GetHasReachedTarget())
			{
				GrapplingHookPointComponent? interactingTarget = InteractingTarget;
				num = ((interactingTarget != null && ((EntityComponent)interactingTarget).Valid) ? 1 : 0);
			}
			else
			{
				num = 0;
			}
			EjectInterruptingSkillId = null;
			if (num != 0)
			{
				return;
			}
			grapplingHookPointComponent = InteractingTarget;
			InteractingTarget = null;
			break;
		}
		case 10002002:
			grapplingHookPointComponent = InteractingTarget;
			PlatformRotationDriver.End();
			InteractingTarget = null;
			break;
		default:
			grapplingHookPointComponent = InteractingTarget;
			InteractingTarget = null;
			break;
		}
		if (grapplingHookPointComponent != null && ((EntityComponent)grapplingHookPointComponent).Valid)
		{
			grapplingHookPointComponent.ChangeHookPointState(EHookPointState.Normal);
			ICompositeSkillSession activeCompositeSession = CharacterExploreModel.Instance.CompositeExploreSkillSession.ActiveCompositeSession;
			if (activeCompositeSession != null && activeCompositeSession.Config.EntrySkillId == skillId)
			{
				if (IsHookEndByInterrupt)
				{
					SendHookEndRequest(grapplingHookPointComponent, activeCompositeSession.Config.Name);
					CharacterExploreModel.Instance.CompositeExploreSkillSession.ActiveCompositeSession = null;
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
					buffer3[0] = ("SkillId", skillId);
					buffer3[1] = ("CompositeName", activeCompositeSession.Config.Name);
					instance3.Info((ELogModule)246, (ELogAuthor)80, "(摩托车)复合探索技能被打断, 入口技能保底发送Exit并清除会话", (ReadOnlySpan<(string, object)>)buffer3);
				}
				else
				{
					Log instance4 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
					buffer4[0] = ("SkillId", skillId);
					buffer4[1] = ("CompositeName", activeCompositeSession.Config.Name);
					instance4.Info((ELogModule)246, (ELogAuthor)80, "(摩托车)复合探索技能: 入口技能正常结束, 跳过SendHookEndRequest", (ReadOnlySpan<(string, object)>)buffer4);
				}
			}
			else
			{
				SendHookEndRequest(grapplingHookPointComponent);
			}
		}
		CancelLockTarget("DoSkillEnd", resetFocusTarget: false);
		TryRemoveEntityListener(skillId);
	}

	private void OnFixHookSkillInterrupt(int entityId, int skillId)
	{
		if (entityId == ((ObjectBase)((EntityComponent)this).Entity).Id && MotorcycleHookDetectRestriction.MotorcycleHookSkillIds.Contains(skillId) && skillId != 10002002)
		{
			IsHookEndByInterrupt = true;
		}
	}

	private void OnEntityRemove(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (InteractingTargetEntityId != handle.Id)
		{
			return;
		}
		Log.Instance.Info((ELogModule)246, (ELogAuthor)80, "(摩托车)探索组件当前交互目标实体被移除", default(ReadOnlySpan<(string, object)>));
		InteractingTarget = null;
		PlatformRotationDriver.End();
		IsHookEndByInterrupt = true;
		foreach (int item in CurrentActiveSkillId)
		{
			if (item != 10001006)
			{
				SkillComponent?.EndSkill(item, "(摩托车)探索组件当前交互目标实体被移除");
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("EntityConfigId", ((Entity)handle.Entity).GetComponent<CreatureDataComponent>()?.GetPbDataId());
				buffer[1] = ("SkillId", item);
				instance.Error((ELogModule)246, (ELogAuthor)80, "(摩托车)探索组件当前交互目标点在技能释放过程中被删除，请检查配置", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		TryRemoveEntityListener(0);
	}

	private void OnVehicleBeenEntered(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (info.IsDriver && info.PassengerEntity != null && info.IsRolePassenger(control: true))
		{
			DriverEntityId = ((ObjectBase)info.PassengerEntity).Id;
			Log.Instance.Info((ELogModule)246, (ELogAuthor)80, "主控角色进入摩托车激活(摩托车)探索组件", default(ReadOnlySpan<(string, object)>));
			OnExploreComponentEnable("OnVehicleBeenEntered");
		}
	}

	private void OnVehicleBeenLeaved(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (info.IsDriver && DriverEntityId == ((ObjectBase)(info.PassengerEntity?)).Id)
		{
			Log.Instance.Info((ELogModule)246, (ELogAuthor)80, "主控角色离开摩托车关闭(摩托车)探索组件", default(ReadOnlySpan<(string, object)>));
			OnExploreComponentDisable("OnVehicleBeenLeaved");
		}
	}

	private void SendPullCollectionPush()
	{
		GrapplingHookPointComponent pullingTarget = PullingTarget;
		if (pullingTarget != null && ((EntityComponent)pullingTarget).Valid)
		{
			BaseActorComponent? actorComponent = ActorComponent;
			if (actorComponent != null && actorComponent.IsAutonomousProxy)
			{
				RoleSceneInteractController.SendPullCollectionPush(((EntityComponent)this).Entity, pullingTarget);
			}
		}
	}

	public long GetPullCollectionBuffIdByTarget()
	{
		GrapplingHookPointComponent pullingTarget = PullingTarget;
		if (pullingTarget == null || !((EntityComponent)pullingTarget).Valid)
		{
			return 640003034L;
		}
		long num = pullingTarget.GetMotorHookEffectBuffId() ?? 640003034;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("EntityConfigId", pullingTarget.EntityConfigId);
		buffer[1] = ("BuffId", num);
		instance.Info((ELogModule)29, (ELogAuthor)80, "[MotorcycleExploreComponent] GetPullCollectionBuffIdByTarget", (ReadOnlySpan<(string, object)>)buffer);
		return num;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		MotorcycleExploreComponent motorcycleExploreComponent = (MotorcycleExploreComponent)(object)componentTemplate;
		if (motorcycleExploreComponent.VehiclePerformComponent == null)
		{
			VehiclePerformComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehiclePerformComponent), "VehiclePerformComponent"))
		{
			return false;
		}
		if (motorcycleExploreComponent.TargetSelector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TargetSelector), "TargetSelector"))
		{
			return false;
		}
		if (motorcycleExploreComponent.TmpHandles != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpHandles), "TmpHandles"))
		{
			return false;
		}
		LevelEventHighlightingSkill = motorcycleExploreComponent.LevelEventHighlightingSkill;
		if (motorcycleExploreComponent.RouletteListDataMotor == null)
		{
			RouletteListDataMotor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RouletteListDataMotor), "RouletteListDataMotor"))
		{
			return false;
		}
		DetectedTargetLegalOnceFlag = motorcycleExploreComponent.DetectedTargetLegalOnceFlag;
		if (motorcycleExploreComponent.CurrentActiveSkillId != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(CurrentActiveSkillId), "CurrentActiveSkillId"))
		{
			return false;
		}
		EjectInterruptingSkillId = motorcycleExploreComponent.EjectInterruptingSkillId;
		DriverEntityId = motorcycleExploreComponent.DriverEntityId;
		PlayerId = motorcycleExploreComponent.PlayerId;
		if (motorcycleExploreComponent.PlatformRotationDriver != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PlatformRotationDriver), "PlatformRotationDriver"))
		{
			return false;
		}
		if (motorcycleExploreComponent.PullingTargetInternal == null)
		{
			PullingTargetInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PullingTargetInternal), "PullingTargetInternal"))
		{
			return false;
		}
		PullingTargetEntityId = motorcycleExploreComponent.PullingTargetEntityId;
		if (motorcycleExploreComponent.SimulatePullingTarget == null)
		{
			SimulatePullingTarget = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SimulatePullingTarget), "SimulatePullingTarget"))
		{
			return false;
		}
		BatchCollectRangeEffectHandleId = motorcycleExploreComponent.BatchCollectRangeEffectHandleId;
		BatchCollectRangeEffectPath = motorcycleExploreComponent.BatchCollectRangeEffectPath;
		AutoDetectDistance = motorcycleExploreComponent.AutoDetectDistance;
		AutoDetectInterval = motorcycleExploreComponent.AutoDetectInterval;
		if (motorcycleExploreComponent.DisableAutoDetectTags == null)
		{
			DisableAutoDetectTags = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DisableAutoDetectTags), "DisableAutoDetectTags"))
		{
			return false;
		}
		LastAutoDetectTimeStamp = motorcycleExploreComponent.LastAutoDetectTimeStamp;
		return true;
	}
}
