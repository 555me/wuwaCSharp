using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Data.Gameplay.MotorRailMove;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.NewWorld.Common.Component;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public class MotorcycleRailMoveComponent : EntityComponent
{
	private const int LOG_THRESHOLD_MOVE_TOO_FAR_DIST_SQUARED = 250000;

	private const float LOG_THRESHOLD_DELTA_TIME_TOO_BIG = 1f;

	private const float MORTOR_MAX_SPEED = 3500f;

	private const float WHEEL_ACCEL = (float)Math.PI * 36f;

	private const float WHEEL_RADIUS = 37f;

	private bool IsInRailMoveMode;

	private MotorcycleRailMoveDataBase? CurrentRailMoveData;

	private readonly Queue<MotorcycleRailMoveDataBase> PendingRailMoveDataQueue = new Queue<MotorcycleRailMoveDataBase>(4);

	private CreatureDataComponent? CreatureDataComp;

	private VehicleActorComponent? ActorComp;

	private VehiclePerformComponent? PerformComp;

	private VehicleTagComponent? TagComp;

	private BaseGameplayCueComponent? CueComp;

	private VehicleBuffComponent? BuffComp;

	private ActorDebugMovementComponent? DebugMoveComp;

	private bool IsInDirectlyEnterRailCd;

	private TimerHandle? DirectlyEnterRailCdHandle;

	private MotorcycleRailComponent? CurrentRailComp;

	private readonly MotorcycleRailMoveConfig DefaultRailMoveConfig = new MotorcycleRailMoveConfig();

	private UDataTable? RailMoveConfigDataTable;

	private readonly Dictionary<string, SMotorRailMoveConfig> RailMoveConfigUeDataCacheMap = new Dictionary<string, SMotorRailMoveConfig>();

	private int LoadConfigHandle = -1;

	private readonly Dictionary<int, HashSet<int>> CurrentCueHandleMap = new Dictionary<int, HashSet<int>>();

	private Transform? VehicleRailMoveTransform;

	private bool SweepWhenApplyVehicleRailMove;

	private Vector? VehicleRailMoveVelocity;

	private MotorcycleRailMoveConfig CurrentRailMoveConfig => CurrentRailComp?.GetRailMoveConfig() ?? DefaultRailMoveConfig;

	public override bool NeedInitInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	public bool GetIsInRailMoveMode()
	{
		return IsInRailMoveMode;
	}

	private void UpdateCurrentRailComp(MotorcycleRailComponent? newRailComp)
	{
		if (newRailComp != CurrentRailComp)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
			buffer[1] = ("OldRailSplineId", CurrentRailComp?.GetRailSplineId());
			buffer[2] = ("NewRailSplineId", newRailComp?.GetRailSplineId());
			instance.Info((ELogModule)314, (ELogAuthor)40, "[MotorcycleRailMoveComponent] 更新当前轨道", (ReadOnlySpan<(string, object)>)buffer);
			if (CurrentRailComp != null)
			{
				OnLeaveRail();
			}
			CurrentRailComp = newRailComp;
			if (CurrentRailComp != null)
			{
				OnEnterRail();
			}
		}
	}

	private void OnEnterRail()
	{
		if (CurrentRailComp == null)
		{
			return;
		}
		int key;
		bool value;
		foreach (KeyValuePair<int, bool> item in CurrentRailMoveConfig.BasicRailMoveConfig.ModifyVehicleTagsOnEnterRail)
		{
			item.Deconstruct(out key, out value);
			int tagId = key;
			bool enable = value;
			SetSelfTagEnable(tagId, enable);
		}
		long key2;
		foreach (KeyValuePair<long, bool> item2 in CurrentRailMoveConfig.BasicRailMoveConfig.ModifyVehicleBuffsOnEnterRail)
		{
			item2.Deconstruct(out key2, out value);
			long buffId = key2;
			bool bEnable = value;
			SetSelfBuffEnable(buffId, bEnable, "摩托入轨修改Buff");
		}
		foreach (KeyValuePair<int, bool> item3 in CurrentRailMoveConfig.BasicRailMoveConfig.ModifyDriverPlayerTagsOnEnterRail)
		{
			item3.Deconstruct(out key, out value);
			int tagId2 = key;
			bool enable2 = value;
			SetPlayerTagEnable(tagId2, enable2);
		}
		foreach (KeyValuePair<long, bool> item4 in CurrentRailMoveConfig.BasicRailMoveConfig.ModifyDriverBuffsOnEnterRail)
		{
			item4.Deconstruct(out key2, out value);
			long buffId2 = key2;
			bool bEnable2 = value;
			SetDriverBuffEnable(buffId2, bEnable2, "摩托入轨修改Buff");
		}
		long railCreatureDataId = CurrentRailComp.GetRailCreatureDataId();
		if (railCreatureDataId != 0L)
		{
			RequestEnterRail(railCreatureDataId);
		}
	}

	private void OnLeaveRail()
	{
		if (CurrentRailComp == null)
		{
			return;
		}
		int key;
		bool value;
		foreach (KeyValuePair<int, bool> item in CurrentRailMoveConfig.BasicRailMoveConfig.ModifyVehicleTagsOnLeaveRail)
		{
			item.Deconstruct(out key, out value);
			int tagId = key;
			bool enable = value;
			SetSelfTagEnable(tagId, enable);
		}
		long key2;
		foreach (KeyValuePair<long, bool> item2 in CurrentRailMoveConfig.BasicRailMoveConfig.ModifyVehicleBuffsOnLeaveRail)
		{
			item2.Deconstruct(out key2, out value);
			long buffId = key2;
			bool bEnable = value;
			SetSelfBuffEnable(buffId, bEnable, "摩托离轨修改Buff");
		}
		foreach (KeyValuePair<int, bool> item3 in CurrentRailMoveConfig.BasicRailMoveConfig.ModifyDriverPlayerTagsOnLeaveRail)
		{
			item3.Deconstruct(out key, out value);
			int tagId2 = key;
			bool enable2 = value;
			SetPlayerTagEnable(tagId2, enable2);
		}
		foreach (KeyValuePair<long, bool> item4 in CurrentRailMoveConfig.BasicRailMoveConfig.ModifyDriverBuffsOnLeaveRail)
		{
			item4.Deconstruct(out key2, out value);
			long buffId2 = key2;
			bool bEnable2 = value;
			SetDriverBuffEnable(buffId2, bEnable2, "摩托离轨修改Buff");
		}
		long railCreatureDataId = CurrentRailComp.GetRailCreatureDataId();
		if (railCreatureDataId != 0L)
		{
			RequestLeaveRail(railCreatureDataId);
		}
		StartAutoEnterRailCd(CurrentRailMoveConfig.BasicRailMoveConfig.AutoEnterRailCdAfterLeaveRail * 1000f);
	}

	private void RequestLeaveRail(long oldRailCreatureDataId)
	{
		MotorSliderRequest val = MotorSliderRequest.Create();
		val.EntityId = oldRailCreatureDataId;
		val.InteractType = (MotorSliderInteractType)1;
		Net.Instance.Call((ERequestMessageId)22317, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			MotorSliderResponse val2 = (MotorSliderResponse)msg;
			if (val2 == null || (int)val2.ErrorCode != 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
				buffer[1] = ("OldRailCreatureDataId", oldRailCreatureDataId);
				buffer[2] = ("ErrorCode", (val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null));
				instance.Error((ELogModule)314, (ELogAuthor)40, "[MotorcycleRailMoveComponent] 请求退出旧轨道失败", (ReadOnlySpan<(string, object)>)buffer);
			}
		}), 0);
	}

	private void RequestEnterRail(long newRailCreatureDataId)
	{
		MotorSliderRequest val = MotorSliderRequest.Create();
		val.EntityId = newRailCreatureDataId;
		val.InteractType = (MotorSliderInteractType)0;
		Net.Instance.Call((ERequestMessageId)22317, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			MotorSliderResponse val2 = (MotorSliderResponse)msg;
			if (val2 == null || (int)val2.ErrorCode != 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
				buffer[1] = ("NewRailCreatureDataId", newRailCreatureDataId);
				buffer[2] = ("ErrorCode", (val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null));
				instance.Error((ELogModule)314, (ELogAuthor)40, "[MotorcycleRailMoveComponent] 请求进入新轨道失败", (ReadOnlySpan<(string, object)>)buffer);
				MotorcycleRailComponent? currentRailComp = CurrentRailComp;
				if (currentRailComp != null && currentRailComp.GetRailCreatureDataId() == newRailCreatureDataId)
				{
					SetFinishCurrentRailMove();
				}
			}
		}), 0);
	}

	private void OnHandleClientEvent(FGameplayTag eventTag)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentRailComp == null || !IsInRailMoveMode || !CurrentRailMoveConfig.BasicRailMoveConfig.ClientEventHandlers.TryGetValue(GameplayTagExtensions.TagId(eventTag), out RailMoveEventHandler value))
		{
			return;
		}
		foreach (var (cueId, flag2) in value.ModifyCues)
		{
			if (flag2)
			{
				PlayCue(cueId);
			}
			else
			{
				RemoveCue(cueId);
			}
		}
	}

	private void PlayCue(int cueId)
	{
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(((ObjectBase)((EntityComponent)this).Entity).Id);
		if (entityById == null || CueComp == null)
		{
			return;
		}
		GameplayCueParam value = new GameplayCueParam
		{
			Instigator = entityById
		};
		int num = CueComp.AddCue(cueId, value);
		if (num != 0 && num != -1)
		{
			if (!CurrentCueHandleMap.TryGetValue(cueId, out HashSet<int> value2))
			{
				value2 = new HashSet<int>();
				CurrentCueHandleMap[cueId] = value2;
			}
			value2.Add(num);
		}
	}

	private void RemoveCue(int cueId)
	{
		if (!CurrentCueHandleMap.TryGetValue(cueId, out HashSet<int> value))
		{
			return;
		}
		foreach (int item in value)
		{
			CueComp?.RemoveCueByHandle(item);
		}
		CurrentCueHandleMap.Remove(cueId);
	}

	private void RemoveAllCue()
	{
		foreach (HashSet<int> value in CurrentCueHandleMap.Values)
		{
			foreach (int item in value)
			{
				CueComp?.RemoveCueByHandle(item);
			}
		}
		CurrentCueHandleMap.Clear();
	}

	public SMotorRailMoveConfig? GetRailMoveConfigUeData(string rowName)
	{
		if (!RailMoveConfigUeDataCacheMap.TryGetValue(rowName, out SMotorRailMoveConfig value))
		{
			if (RailMoveConfigDataTable == null)
			{
				LoadRailMoveConfigDataTable(bAsync: false);
			}
			value = DataTableUtil.GetDataTableRow<SMotorRailMoveConfig>(RailMoveConfigDataTable, rowName);
			if ((UnrealScriptStructProxy)(object)value == (UnrealScriptStructProxy)null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
				buffer[1] = ("RowName", rowName);
				instance.Error((ELogModule)314, (ELogAuthor)40, "[MotorcycleRailMoveComponent] 查询摩托滑轨配置失败", (ReadOnlySpan<(string, object)>)buffer);
				return null;
			}
			RailMoveConfigUeDataCacheMap[rowName] = value;
		}
		return value;
	}

	public void UpdateDefaultRailMoveConfig()
	{
		MotorcycleRailMoveUtils.Instance.UpdateRailMoveConfig("Default", DefaultRailMoveConfig, GetRailMoveConfigUeData);
	}

	private void LoadRailMoveConfigDataTable(bool bAsync = true)
	{
		if (LoadConfigHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadConfigHandle);
			LoadConfigHandle = -1;
		}
		if (RailMoveConfigDataTable != null)
		{
			return;
		}
		string dtPath = "/Game/Aki/Data/Gameplay/MotorRailMove/DT_MotorRailMoveConfig.DT_MotorRailMoveConfig";
		if (bAsync)
		{
			bool wasCallback = false;
			int num = ResourceSystem.Instance.LoadAsync<UDataTable>(dtPath, (Action<UDataTable, string>)((UDataTable? asset, string path) =>
			{
				wasCallback = true;
				if (asset == null)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
					buffer2[1] = ("DtPath", dtPath);
					instance2.Error((ELogModule)314, (ELogAuthor)40, "[MotorcycleRailMoveComponent] 加载轨道移动配置DT表失败", (ReadOnlySpan<(string, object)>)buffer2);
				}
				else
				{
					RailMoveConfigDataTable = asset;
					if (LoadConfigHandle != -1)
					{
						ResourceSystem.Instance.CancelAsyncLoad(LoadConfigHandle);
						LoadConfigHandle = -1;
					}
				}
			}), 100, "js_undefined");
			if (!wasCallback && num != -1)
			{
				LoadConfigHandle = num;
			}
		}
		else
		{
			UDataTable val = ResourceSystem.Instance.Load<UDataTable>(dtPath, "js_undefined");
			if (val == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
				buffer[1] = ("DtPath", dtPath);
				instance.Error((ELogModule)314, (ELogAuthor)40, "[MotorcycleRailMoveComponent] 加载轨道移动配置DT表失败", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				RailMoveConfigDataTable = val;
			}
		}
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		LoadRailMoveConfigDataTable();
		return true;
	}

	protected override bool OnInit()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<VehicleActorComponent>();
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		return true;
	}

	protected override void OnActivate()
	{
		UpdateDefaultRailMoveConfig();
		PerformComp = ((EntityComponent)this).Entity.GetComponent<VehiclePerformComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<VehicleTagComponent>();
		CueComp = ((EntityComponent)this).Entity.GetComponent<BaseGameplayCueComponent>();
		BuffComp = ((EntityComponent)this).Entity.GetComponent<VehicleBuffComponent>();
		DebugMoveComp = ((EntityComponent)this).Entity.GetComponent<ActorDebugMovementComponent>();
		if (!EventSystem.Instance.HasWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.CharBeforeSkillWithTarget, OnBeforeSkill))
		{
			EventSystem.Instance.AddWithTargetUseHoldKey((object)this, (object)((EntityComponent)this).Entity, EEventName.CharBeforeSkillWithTarget, (Delegate)new Action<int, bool>(OnBeforeSkill));
		}
		if (!EventSystem.Instance.HasWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenEntered, OnVehicleBeenEntered))
		{
			EventSystem.Instance.AddWithTargetUseHoldKey<VehiclePassengerInfo, bool>(this, ((EntityComponent)this).Entity, EEventName.OnVehicleBeenEntered, OnVehicleBeenEntered);
		}
		if (!EventSystem.Instance.HasWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenLeaved, OnVehicleBeenLeaved))
		{
			EventSystem.Instance.AddWithTargetUseHoldKey<VehiclePassengerInfo, bool>(this, ((EntityComponent)this).Entity, EEventName.OnVehicleBeenLeaved, OnVehicleBeenLeaved);
		}
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveAllTargetUseKey(this);
		StopDirectlyEnterRailCd();
		return true;
	}

	private void OnBeforeSkill(int skillId, bool isAutonomousProxy)
	{
		if (RailMoveConfigDataTable == null)
		{
			return;
		}
		VehicleActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.IsAutonomousProxy)
		{
			if (skillId == CurrentRailMoveConfig.JumpAlongRailConfig.SkillId)
			{
				OnJumpAlongRailSkill();
			}
			else if (skillId == CurrentRailMoveConfig.SwitchRailConfig.SkillId)
			{
				OnJumpSwitchRailSkill();
			}
			else if (skillId == CurrentRailMoveConfig.JumpOffRailConfig.SkillId)
			{
				OnJumpOffRailSkill();
			}
			else if (skillId == CurrentRailMoveConfig.JumpToRailConfig.SkillId)
			{
				OnJumpToRailSkill();
			}
			else if ((CurrentRailMoveData != null || PendingRailMoveDataQueue.Size != 0) && !CurrentRailMoveConfig.BasicRailMoveConfig.AllowUseSkillIds.Contains(skillId))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
				buffer[1] = ("SkillId", skillId);
				instance.Info((ELogModule)314, (ELogAuthor)40, "[MotorcycleRailMoveComponent] 尝试使用滑轨中不允许的技能，自动退出摩托滑轨", (ReadOnlySpan<(string, object)>)buffer);
				SetClearAllRailMoveAndTickImmediately();
			}
		}
	}

	private void OnJumpAlongRailSkill()
	{
		if (IsInRailMoveMode)
		{
			TryJumpAlongRail();
		}
	}

	private void OnJumpSwitchRailSkill()
	{
		if (!IsInRailMoveMode)
		{
			return;
		}
		Dictionary<EInputAxis, float> dictionary = InputModel.Instance?.GetAxisValues();
		float? num = ((dictionary != null) ? DictionaryExtension.GetValueOrNull<EInputAxis, float>((IReadOnlyDictionary<EInputAxis, float>)dictionary, EInputAxis.MoveRight) : ((float?)null));
		if (num.HasValue && num != 0f)
		{
			if (num < 0f)
			{
				TrySwitchToSideRail(EMotorcycleSide.Left);
			}
			else
			{
				TrySwitchToSideRail(EMotorcycleSide.Right);
			}
		}
	}

	private void OnJumpOffRailSkill()
	{
		if (!IsInRailMoveMode)
		{
			return;
		}
		Dictionary<EInputAxis, float> dictionary = InputModel.Instance?.GetAxisValues();
		float? num = ((dictionary != null) ? DictionaryExtension.GetValueOrNull<EInputAxis, float>((IReadOnlyDictionary<EInputAxis, float>)dictionary, EInputAxis.MoveRight) : ((float?)null));
		if (num.HasValue && num != 0f)
		{
			if (num < 0f)
			{
				TryJumpOffFromRail(EMotorcycleSide.Left);
			}
			else
			{
				TryJumpOffFromRail(EMotorcycleSide.Right);
			}
		}
	}

	private void OnJumpToRailSkill()
	{
		if (!IsInRailMoveMode)
		{
			TryJumpEnterRailMove();
		}
	}

	protected void OnVehicleBeenEntered(VehiclePassengerInfo info, bool byChangeRole)
	{
	}

	protected void OnVehicleBeenLeaved(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (info.IsDriver)
		{
			SetClearAllRailMoveAndTickImmediately();
		}
	}

	protected override void OnTick(float delta)
	{
		if (RailMoveConfigDataTable != null)
		{
			OnTickRailMove(delta * 0.001f);
			OnTickCheckRail();
			OnTickCheckInput();
			OnTickCheckSkill();
		}
	}

	private void OnTickRailMove(float deltaSeconds)
	{
		MotorcycleRailMoveDataBase currentRailMoveData = CurrentRailMoveData;
		MotorcycleRailMoveDataBase? currentRailMoveData2 = CurrentRailMoveData;
		if (currentRailMoveData2 != null && currentRailMoveData2.IsFinishMove)
		{
			if (CurrentRailMoveData.IsFinishMoveOnFailure)
			{
				Log.Instance.Info((ELogModule)314, (ELogAuthor)40, "VehicleRailMoveData因失败而结束，清除后续滑轨移动", new ReadOnlySpan<(string, object)>(("Type", (object)CurrentRailMoveData.Type)));
				PendingRailMoveDataQueue.Clear();
			}
			CurrentRailMoveData.Exit();
			CurrentRailMoveData = null;
		}
		if (CurrentRailMoveData == null && PendingRailMoveDataQueue.Size > 0)
		{
			CurrentRailMoveData = PendingRailMoveDataQueue.Pop();
			if (!CurrentRailMoveData.Enter(currentRailMoveData))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
				buffer[1] = ("RailMoveDataType", CurrentRailMoveData.Type);
				instance.Warn((ELogModule)314, (ELogAuthor)40, "[MotorcycleRailMoveComponent] 尝试进入目标MoveData失败，自动退出，并清除后续滑轨移动", (ReadOnlySpan<(string, object)>)buffer);
				PendingRailMoveDataQueue.Clear();
				CurrentRailMoveData.Exit();
				CurrentRailMoveData = null;
			}
		}
		if (currentRailMoveData == null && CurrentRailMoveData != null)
		{
			UpdateCurrentRailComp(CurrentRailMoveData.RelatedRail);
			OnEnterRailMove();
		}
		else if (currentRailMoveData != null && CurrentRailMoveData == null)
		{
			OnLeaveRailMove();
			UpdateCurrentRailComp(null);
		}
		else
		{
			UpdateCurrentRailComp(CurrentRailMoveData?.RelatedRail);
		}
		if (!IsInRailMoveMode || CurrentRailMoveData == null)
		{
			return;
		}
		if (deltaSeconds > 1f)
		{
			if (SundryModel.Instance.GetModuleDebugLevel("MotorRailMove") > 0)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
				buffer2[1] = ("deltaSeconds", deltaSeconds);
				instance2.Error((ELogModule)314, (ELogAuthor)40, "[MotorcycleRailMoveComponent] Delta time too big!", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
				buffer3[1] = ("deltaSeconds", deltaSeconds);
				instance3.Warn((ELogModule)314, (ELogAuthor)40, "[MotorcycleRailMoveComponent] Delta time too big!", (ReadOnlySpan<(string, object)>)buffer3);
			}
		}
		CurrentRailMoveData.Tick(deltaSeconds);
		ApplyRailMove(deltaSeconds);
	}

	private void ApplyRailMove(float deltaSeconds)
	{
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp?.VehicleMoveComp == null)
		{
			return;
		}
		VehicleMoveComponent vehicleMoveComp = ActorComp.VehicleMoveComp;
		if (SundryModel.Instance.GetModuleDebugLevel("MotorRailMove") > 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
			buffer[1] = ("DeltaSec", deltaSeconds);
			ref(string, object) reference = ref buffer[2];
			Transform? vehicleRailMoveTransform = VehicleRailMoveTransform;
			reference = ("Dist", (((vehicleRailMoveTransform != null) ? vehicleRailMoveTransform.GetLocation() : null) != null && ActorComp.Owner != null) ? ((object)Vector.Dist(VehicleRailMoveTransform.GetLocation(), ActorComp.ActorLocationProxy)) : null);
			instance.Info((ELogModule)314, (ELogAuthor)40, "[MotorcycleRailMoveComponent] ApplyRailMove", (ReadOnlySpan<(string, object)>)buffer);
		}
		UKuroVehicleMovementComponent vehicleMovement = vehicleMoveComp.VehicleMovement;
		if (VehicleRailMoveVelocity != null)
		{
			vehicleMoveComp.SetForceSpeed((IVector)(object)VehicleRailMoveVelocity);
			UMotorWheelDisplayInfoObject val = ((vehicleMovement != null) ? vehicleMovement.WheelDisplayInfosObj : null);
			if (val != null && val.DisplayInfos.Num() >= 2)
			{
				float wheelSpeed = (float)VehicleRailMoveVelocity.Size() / 37f;
				val.DisplayInfos.Get(0).WheelSpeed = wheelSpeed;
				val.DisplayInfos.Get(1).WheelSpeed = wheelSpeed;
				val.DisplayInfos.Get(0).WheelAccel = (float)Math.PI * 36f;
				val.DisplayInfos.Get(1).WheelAccel = (float)Math.PI * 36f;
			}
			ActorComp.ResetCachedVelocityTime();
		}
		if (VehicleRailMoveTransform == null || vehicleMovement == null)
		{
			return;
		}
		vehicleMovement.UpdateMotorRailMoveTransform(deltaSeconds, VehicleRailMoveTransform.ToUeTransform(), true, SweepWhenApplyVehicleRailMove);
		DebugMoveComp?.MarkDebugRecord("MotorcycleRailMoveComponent应用移动后", (EKDMRecordType)15);
		if (PerformComp != null)
		{
			foreach (VehiclePassengerInfo value in PerformComp.PassengerInfoMap.Values)
			{
				Entity? passengerEntity = value.PassengerEntity;
				((passengerEntity != null) ? passengerEntity.GetComponent<ActorDebugMovementComponent>() : null)?.MarkDebugRecord("MotorcycleRailMoveComponent应用移动后", (EKDMRecordType)15);
			}
		}
		ActorComp.ResetLocationCachedTime();
		ActorComp.ResetRotationCachedTime();
	}

	private void OnEnterRailMove()
	{
		if (IsInRailMoveMode)
		{
			return;
		}
		IsInRailMoveMode = true;
		if (ActorComp?.VehicleMoveComp != null)
		{
			ActorComp.VehicleMoveComp.IsSpecialMove = true;
			ActorComp.VehicleMoveComp.DisableUeMovementTick("进入滑轨移动");
			UKuroVehicleMovementComponent? vehicleMovement = ActorComp.VehicleMoveComp.VehicleMovement;
			if (vehicleMovement != null)
			{
				vehicleMovement.ResetMotorRailMoveData();
			}
		}
		SetSelfTagEnable(GameplayTagDefine.EGameplayTagId["载具.摩托.滑轨.滑轨移动中"], enable: true);
		SetPlayerTagEnable(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.滑轨.滑轨移动中"], enable: true);
		if (!EventSystem.Instance.Has<FGameplayTag>(EEventName.CheckClientEvent, OnHandleClientEvent))
		{
			EventSystem.Instance.Add<FGameplayTag>(EEventName.CheckClientEvent, OnHandleClientEvent);
		}
	}

	private void OnLeaveRailMove()
	{
		if (!IsInRailMoveMode)
		{
			return;
		}
		IsInRailMoveMode = false;
		VehicleRailMoveTransform = null;
		SweepWhenApplyVehicleRailMove = false;
		VehicleRailMoveVelocity = null;
		if (ActorComp?.VehicleMoveComp != null)
		{
			ActorComp.VehicleMoveComp.IsSpecialMove = false;
			ActorComp.VehicleMoveComp.EnableUeMovementTick("退出滑轨移动");
			UKuroVehicleMovementComponent? vehicleMovement = ActorComp.VehicleMoveComp.VehicleMovement;
			if (vehicleMovement != null)
			{
				vehicleMovement.ResetMotorRailMoveData();
			}
		}
		SetSelfTagEnable(GameplayTagDefine.EGameplayTagId["载具.摩托.滑轨.滑轨移动中"], enable: false);
		SetPlayerTagEnable(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.滑轨.滑轨移动中"], enable: false);
		if (EventSystem.Instance.Has<FGameplayTag>(EEventName.CheckClientEvent, OnHandleClientEvent))
		{
			EventSystem.Instance.Remove<FGameplayTag>(EEventName.CheckClientEvent, OnHandleClientEvent);
		}
		RemoveAllCue();
		StartAutoEnterRailCd(CurrentRailMoveConfig.BasicRailMoveConfig.AutoEnterRailCdAfterLeaveRailMove * 1000f);
	}

	private void OnTickCheckRail()
	{
		if (PerformComp?.Driver != null && ((ObjectBase)PerformComp.Driver).Id == Global.BaseCharacter?.GetEntityIdNoBlueprint() && ActorComp != null)
		{
			TickCheckRailForEnter();
			TickCheckRailForSwitch();
		}
	}

	private void TickCheckRailForEnter()
	{
		bool enable = false;
		MotorcycleRailComponent motorcycleRailComponent = FindRailAndDistForDirectlyEnter();
		if (motorcycleRailComponent != null)
		{
			AddDirectlyEnterTargetRailMove(motorcycleRailComponent);
		}
		else if (FindRailAndDistForJumpEnter() != null)
		{
			enable = true;
		}
		SetSelfTagEnable(GameplayTagDefine.EGameplayTagId["载具.摩托.滑轨.能够跳跃上轨"], enable);
	}

	private MotorcycleRailComponent? FindRailAndDistForDirectlyEnter()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Invalid comparison between Unknown and I4
		if (IsInDirectlyEnterRailCd)
		{
			return null;
		}
		if (ActorComp == null || IsInRailMoveMode)
		{
			return null;
		}
		if (!PendingRailMoveDataQueue.Empty)
		{
			return null;
		}
		if (CurrentRailMoveData != null)
		{
			return null;
		}
		if (IsInNotAllowedSkill())
		{
			return null;
		}
		double num = double.MaxValue;
		MotorcycleRailComponent motorcycleRailComponent = null;
		foreach (MotorcycleRailComponent item in MotorcycleRailComponent.AllRailsThatPlayerInRange)
		{
			if ((int)item.GetRailSplineType().GetValueOrDefault() != 11)
			{
				continue;
			}
			double distanceToRail = item.GetDistanceToRail(VehicleRailMoveGetter);
			if (!(distanceToRail < 0.0) && !(distanceToRail >= num))
			{
				if (item.GetRailMoveConfig() == null)
				{
					item.InitRailMoveConfig(GetRailMoveConfigUeData);
				}
				if (item.CheckIsRailCanDirectlyEnter(VehicleRailMoveGetter))
				{
					num = distanceToRail;
					motorcycleRailComponent = item;
				}
			}
		}
		if (motorcycleRailComponent != null)
		{
			return motorcycleRailComponent;
		}
		return null;
	}

	private MotorcycleRailComponent? FindRailAndDistForJumpEnter()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		if (ActorComp == null || IsInRailMoveMode)
		{
			return null;
		}
		if (!PendingRailMoveDataQueue.Empty)
		{
			return null;
		}
		if (CurrentRailMoveData != null)
		{
			return null;
		}
		if (IsInNotAllowedSkill())
		{
			return null;
		}
		double num = double.MaxValue;
		MotorcycleRailComponent motorcycleRailComponent = null;
		foreach (MotorcycleRailComponent item in MotorcycleRailComponent.AllRailsThatPlayerInRange)
		{
			if ((int)item.GetRailSplineType().GetValueOrDefault() != 11)
			{
				continue;
			}
			double distanceToRail = item.GetDistanceToRail(VehicleRailMoveGetter);
			if (!(distanceToRail < 0.0) && !(distanceToRail >= num))
			{
				if (item.GetRailMoveConfig() == null)
				{
					item.InitRailMoveConfig(GetRailMoveConfigUeData);
				}
				if (item.CheckIsRailCanJumpEnter(VehicleRailMoveGetter))
				{
					num = distanceToRail;
					motorcycleRailComponent = item;
				}
			}
		}
		if (motorcycleRailComponent != null)
		{
			return motorcycleRailComponent;
		}
		return null;
	}

	private void TickCheckRailForSwitch()
	{
		bool flag = FindSideRailForSwitch(EMotorcycleSide.Left) != null;
		bool flag2 = FindSideRailForSwitch(EMotorcycleSide.Right) != null;
		SetPlayerTagEnable(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.滑轨.能够左跳"], flag);
		SetPlayerTagEnable(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.滑轨.能够右跳"], flag2);
		SetSelfTagEnable(GameplayTagDefine.EGameplayTagId["载具.摩托.滑轨.能够切轨"], flag | flag2);
	}

	private MotorcycleRailComponent? FindSideRailForSwitch(EMotorcycleSide sideToFind)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Invalid comparison between Unknown and I4
		if (ActorComp == null || !IsInRailMoveMode)
		{
			return null;
		}
		if (!PendingRailMoveDataQueue.Empty)
		{
			return null;
		}
		if (CurrentRailMoveData == null)
		{
			return null;
		}
		if (!(CurrentRailMoveData is MotorcycleAccelerateAlongRailMoveData motorcycleAccelerateAlongRailMoveData))
		{
			return null;
		}
		IMotorSlideSplinePoint currentSegmentPointOption = motorcycleAccelerateAlongRailMoveData.GetCurrentSegmentPointOption();
		if (currentSegmentPointOption == null)
		{
			return null;
		}
		bool isMoveAlongSplineForward = motorcycleAccelerateAlongRailMoveData.GetIsMoveAlongSplineForward();
		int? num = null;
		if (sideToFind != EMotorcycleSide.Left)
		{
			num = (isMoveAlongSplineForward ? currentSegmentPointOption.RightTargetId : currentSegmentPointOption.LeftTargetId);
		}
		else
		{
			num = (isMoveAlongSplineForward ? currentSegmentPointOption.LeftTargetId : currentSegmentPointOption.RightTargetId);
		}
		if (num.HasValue)
		{
			CreatureModel instance = CreatureModel.Instance;
			object obj;
			if (instance == null)
			{
				obj = null;
			}
			else
			{
				EntityHandle? entityByPbDataId = instance.GetEntityByPbDataId(num.Value);
				if (entityByPbDataId == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = entityByPbDataId.Entity;
					obj = ((entity != null) ? ((Entity)entity).GetComponent<MotorcycleRailComponent>() : null);
				}
			}
			MotorcycleRailComponent motorcycleRailComponent = (MotorcycleRailComponent)obj;
			if (motorcycleRailComponent != null && (int)motorcycleRailComponent.GetRailSplineType().GetValueOrDefault() == 11)
			{
				if (motorcycleRailComponent.GetRailMoveConfig() == null)
				{
					motorcycleRailComponent.InitRailMoveConfig(GetRailMoveConfigUeData);
				}
				motorcycleRailComponent.CheckIsRailCanSwitch(VehicleRailMoveGetter);
				if (motorcycleRailComponent.GetRelativeSideOfTarget(VehicleRailMoveGetter) == sideToFind)
				{
					return motorcycleRailComponent;
				}
			}
		}
		return null;
	}

	private void OnTickCheckSkill()
	{
		if (CurrentRailMoveData != null && IsInNotAllowedSkill())
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
			instance.Warn((ELogModule)314, (ELogAuthor)40, "[MotorcycleRailMoveComponent] 检测到使用滑轨中不允许的技能，自动退出摩托滑轨", new ReadOnlySpan<(string, object)>(in reference));
			SetClearAllRailMove();
		}
	}

	private void OnTickCheckInput()
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (IsInRailMoveMode)
		{
			Dictionary<EInputAxis, float> dictionary = InputModel.Instance?.GetAxisValues();
			float? num = ((dictionary != null) ? DictionaryExtension.GetValueOrNull<EInputAxis, float>((IReadOnlyDictionary<EInputAxis, float>)dictionary, EInputAxis.MoveRight) : ((float?)null));
			flag = num.HasValue && num != 0f;
		}
		SetSelfTagEnable(GameplayTagDefine.EGameplayTagId["载具.摩托.滑轨.输入.左右输入"], flag);
		if (flag && GetSelfTagEnable(GameplayTagDefine.EGameplayTagId["载具.摩托.滑轨.能够切轨"]))
		{
			((EntityComponent)this).Entity.GetComponent<VehicleSkillComponent>()?.BeginSkillAsync(CurrentRailMoveConfig.SwitchRailConfig.SkillId, new SkillParam
			{
				Reason = "[MotorcycleRailMoveComponent] 释放切轨技能"
			});
		}
	}

	private void SetPlayerTagEnable(int tagId, bool enable)
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		if (FormationDataController.Instance.IsPlayerExist(playerId))
		{
			bool flag = FormationDataController.Instance.HasPlayerTag(playerId, tagId, checkInTagContainer: true);
			if (enable && !flag)
			{
				FormationDataController.Instance.AddPlayerTag(playerId, tagId);
			}
			else if (!enable & flag)
			{
				FormationDataController.Instance.RemovePlayerTag(playerId, tagId);
			}
		}
	}

	private void SetSelfTagEnable(int tagId, bool enable)
	{
		VehicleTagComponent tagComp = TagComp;
		if (tagComp != null)
		{
			bool flag = tagComp.HasTag(tagId);
			if (enable && !flag)
			{
				tagComp.AddTag(tagId);
			}
			else if (!enable & flag)
			{
				tagComp.RemoveTag(tagId);
			}
		}
	}

	private bool GetSelfTagEnable(int tagId)
	{
		return TagComp?.HasTag(tagId) ?? false;
	}

	private void SetSelfBuffEnable(long buffId, bool bEnable, string reason)
	{
		if (CreatureDataComp != null && BuffComp != null)
		{
			if (bEnable)
			{
				BuffComp?.AddBuff(buffId, new AddBuffParam
				{
					InstigatorId = CreatureDataComp.GetCreatureDataId(),
					Reason = reason,
					PreMessageId = CreatureDataComp.MotorContextId
				});
			}
			else
			{
				BuffComp?.RemoveBuff(buffId, -1, reason, CreatureDataComp.MotorContextId);
			}
		}
	}

	private void SetDriverBuffEnable(long buffId, bool bEnable, string reason)
	{
		if (CreatureDataComp == null)
		{
			return;
		}
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			Entity? entityNoBlueprint = baseCharacter.GetEntityNoBlueprint();
			obj = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<RoleBuffComponent>() : null);
		}
		RoleBuffComponent roleBuffComponent = (RoleBuffComponent)obj;
		if (roleBuffComponent != null)
		{
			if (bEnable)
			{
				roleBuffComponent.AddBuff(buffId, new AddBuffParam
				{
					InstigatorId = CreatureDataComp.GetCreatureDataId(),
					Reason = reason,
					PreMessageId = CreatureDataComp.MotorContextId
				});
			}
			else
			{
				roleBuffComponent.RemoveBuff(buffId, -1, reason, CreatureDataComp.MotorContextId);
			}
		}
	}

	public void SetClearAllRailMove()
	{
		if (CurrentRailMoveData != null)
		{
			CurrentRailMoveData.IsFinishMove = true;
		}
		PendingRailMoveDataQueue.Clear();
	}

	public void SetClearAllRailMoveAndTickImmediately()
	{
		if (CurrentRailMoveData != null)
		{
			CurrentRailMoveData.IsFinishMove = true;
		}
		PendingRailMoveDataQueue.Clear();
		((EntityComponent)this).OnTick(0f);
	}

	public void SetFinishCurrentRailMove()
	{
		if (CurrentRailMoveData != null)
		{
			CurrentRailMoveData.IsFinishMove = true;
		}
	}

	public void TryJumpToSpecifiedRail(MotorcycleRailComponent railComp)
	{
		if (railComp != null && ((EntityComponent)railComp).Entity.IsInit)
		{
			if (IsInRailMoveMode)
			{
				SetClearAllRailMove();
			}
			AddJumpToTargetRailMove(railComp);
		}
	}

	public void TryDirectlyEnterSpecifiedRail(MotorcycleRailComponent railComp)
	{
		if (railComp != null && ((EntityComponent)railComp).Entity.IsInit)
		{
			if (IsInRailMoveMode)
			{
				SetClearAllRailMove();
			}
			AddDirectlyEnterTargetRailMove(railComp);
		}
	}

	private void AddJumpToTargetRailMove(MotorcycleRailComponent railComp)
	{
		USplineComponent? railSplineComp = railComp.GetRailSplineComp();
		SplineCurve railSplineCurve = railComp.GetRailSplineCurve();
		ISplineType? railSplineData = railComp.GetRailSplineData();
		IMotorSlideSpline val = (IMotorSlideSpline)(object)((railSplineData is IMotorSlideSpline) ? railSplineData : null);
		if (railComp.GetRailMoveConfig() == null)
		{
			railComp.InitRailMoveConfig(GetRailMoveConfigUeData);
		}
		MotorcycleRailMoveConfig railMoveConfig = railComp.GetRailMoveConfig();
		if (railSplineComp == null || val == null || railMoveConfig == null || railSplineCurve == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
			instance.Warn((ELogModule)314, (ELogAuthor)40, "[MotorcycleRailMoveComponent] AddJumpToTargetRailMove失败", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		MotorcycleJumpToRailMoveData motorcycleJumpToRailMoveData = new MotorcycleJumpToRailMoveData(((EntityComponent)this).Entity, railComp);
		motorcycleJumpToRailMoveData.MoveConfig.DeepCopy(railMoveConfig);
		motorcycleJumpToRailMoveData.TargetSpline = railSplineCurve;
		motorcycleJumpToRailMoveData.GravityDir.DeepCopy(GravityUtils.Instance.GetGravityDirectForActor(ActorComp));
		motorcycleJumpToRailMoveData.MoveUpdater = VehicleRailMoveUpdater;
		motorcycleJumpToRailMoveData.MoveGetter = VehicleRailMoveGetter;
		PendingRailMoveDataQueue.Push((MotorcycleRailMoveDataBase)motorcycleJumpToRailMoveData);
		MotorcycleAccelerateAlongRailMoveData motorcycleAccelerateAlongRailMoveData = new MotorcycleAccelerateAlongRailMoveData(((EntityComponent)this).Entity, railComp);
		motorcycleAccelerateAlongRailMoveData.MoveConfig.DeepCopy(railMoveConfig);
		motorcycleAccelerateAlongRailMoveData.Spline = railSplineCurve;
		motorcycleAccelerateAlongRailMoveData.SplinePointOptions.AddRange(val.Points);
		motorcycleAccelerateAlongRailMoveData.MoveUpdater = VehicleRailMoveUpdater;
		motorcycleAccelerateAlongRailMoveData.MoveGetter = VehicleRailMoveGetter;
		PendingRailMoveDataQueue.Push((MotorcycleRailMoveDataBase)motorcycleAccelerateAlongRailMoveData);
	}

	private void AddDirectlyEnterTargetRailMove(MotorcycleRailComponent railComp)
	{
		USplineComponent? railSplineComp = railComp.GetRailSplineComp();
		SplineCurve railSplineCurve = railComp.GetRailSplineCurve();
		ISplineType? railSplineData = railComp.GetRailSplineData();
		IMotorSlideSpline val = (IMotorSlideSpline)(object)((railSplineData is IMotorSlideSpline) ? railSplineData : null);
		if (railComp.GetRailMoveConfig() == null)
		{
			railComp.InitRailMoveConfig(GetRailMoveConfigUeData);
		}
		MotorcycleRailMoveConfig railMoveConfig = railComp.GetRailMoveConfig();
		if (railSplineComp == null || val == null || railMoveConfig == null || railSplineCurve == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
			instance.Warn((ELogModule)314, (ELogAuthor)40, "[MotorcycleRailMoveComponent] AddDirectlyEnterTargetRailMove失败", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		MotorcycleSimpleMoveToRailMoveData motorcycleSimpleMoveToRailMoveData = new MotorcycleSimpleMoveToRailMoveData(((EntityComponent)this).Entity, railComp);
		motorcycleSimpleMoveToRailMoveData.MoveConfig.DeepCopy(railMoveConfig);
		motorcycleSimpleMoveToRailMoveData.TargetSpline = railSplineCurve;
		motorcycleSimpleMoveToRailMoveData.MoveUpdater = VehicleRailMoveUpdater;
		motorcycleSimpleMoveToRailMoveData.MoveGetter = VehicleRailMoveGetter;
		PendingRailMoveDataQueue.Push((MotorcycleRailMoveDataBase)motorcycleSimpleMoveToRailMoveData);
		MotorcycleAccelerateAlongRailMoveData motorcycleAccelerateAlongRailMoveData = new MotorcycleAccelerateAlongRailMoveData(((EntityComponent)this).Entity, railComp);
		motorcycleAccelerateAlongRailMoveData.MoveConfig.DeepCopy(railMoveConfig);
		motorcycleAccelerateAlongRailMoveData.Spline = railSplineCurve;
		motorcycleAccelerateAlongRailMoveData.SplinePointOptions.AddRange(val.Points);
		motorcycleAccelerateAlongRailMoveData.MoveUpdater = VehicleRailMoveUpdater;
		motorcycleAccelerateAlongRailMoveData.MoveGetter = VehicleRailMoveGetter;
		PendingRailMoveDataQueue.Push((MotorcycleRailMoveDataBase)motorcycleAccelerateAlongRailMoveData);
	}

	private void AddSwitchTargetRailMove(MotorcycleRailComponent railComp)
	{
		USplineComponent? railSplineComp = railComp.GetRailSplineComp();
		SplineCurve railSplineCurve = railComp.GetRailSplineCurve();
		ISplineType? railSplineData = railComp.GetRailSplineData();
		IMotorSlideSpline val = (IMotorSlideSpline)(object)((railSplineData is IMotorSlideSpline) ? railSplineData : null);
		if (railComp.GetRailMoveConfig() == null)
		{
			railComp.InitRailMoveConfig(GetRailMoveConfigUeData);
		}
		MotorcycleRailMoveConfig railMoveConfig = railComp.GetRailMoveConfig();
		if (railSplineComp == null || val == null || railMoveConfig == null || railSplineCurve == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
			instance.Warn((ELogModule)314, (ELogAuthor)40, "[MotorcycleRailMoveComponent] AddSwitchTargetRailMove失败", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		MotorcycleSwitchRailMoveData motorcycleSwitchRailMoveData = new MotorcycleSwitchRailMoveData(((EntityComponent)this).Entity, CurrentRailComp);
		motorcycleSwitchRailMoveData.MoveConfig.DeepCopy(railMoveConfig);
		motorcycleSwitchRailMoveData.TargetSpline = railSplineCurve;
		motorcycleSwitchRailMoveData.GravityDir.DeepCopy(GravityUtils.Instance.GetGravityDirectForActor(ActorComp));
		motorcycleSwitchRailMoveData.MoveUpdater = VehicleRailMoveUpdater;
		motorcycleSwitchRailMoveData.MoveGetter = VehicleRailMoveGetter;
		PendingRailMoveDataQueue.Push((MotorcycleRailMoveDataBase)motorcycleSwitchRailMoveData);
		MotorcycleAccelerateAlongRailMoveData motorcycleAccelerateAlongRailMoveData = new MotorcycleAccelerateAlongRailMoveData(((EntityComponent)this).Entity, railComp);
		motorcycleAccelerateAlongRailMoveData.MoveConfig.DeepCopy(railMoveConfig);
		motorcycleAccelerateAlongRailMoveData.Spline = railSplineCurve;
		motorcycleAccelerateAlongRailMoveData.SplinePointOptions.AddRange(val.Points);
		motorcycleAccelerateAlongRailMoveData.MoveUpdater = VehicleRailMoveUpdater;
		motorcycleAccelerateAlongRailMoveData.MoveGetter = VehicleRailMoveGetter;
		PendingRailMoveDataQueue.Push((MotorcycleRailMoveDataBase)motorcycleAccelerateAlongRailMoveData);
	}

	private void AddJumpOffFromCurrentRailMove(MotorcycleRailComponent railComp, EMotorcycleSide side)
	{
		USplineComponent? railSplineComp = railComp.GetRailSplineComp();
		SplineCurve railSplineCurve = railComp.GetRailSplineCurve();
		ISplineType? railSplineData = railComp.GetRailSplineData();
		IMotorSlideSpline val = (IMotorSlideSpline)(object)((railSplineData is IMotorSlideSpline) ? railSplineData : null);
		if (railComp.GetRailMoveConfig() == null)
		{
			railComp.InitRailMoveConfig(GetRailMoveConfigUeData);
		}
		MotorcycleRailMoveConfig railMoveConfig = railComp.GetRailMoveConfig();
		if (railSplineComp == null || val == null || railMoveConfig == null || railSplineCurve == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
			instance.Warn((ELogModule)314, (ELogAuthor)40, "[MotorcycleRailMoveComponent] AddDirectlyEnterTargetRailMove失败", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		MotorcycleJumpFromRailMoveData motorcycleJumpFromRailMoveData = new MotorcycleJumpFromRailMoveData(((EntityComponent)this).Entity, railComp);
		motorcycleJumpFromRailMoveData.MoveConfig.DeepCopy(railMoveConfig);
		motorcycleJumpFromRailMoveData.Spline = railSplineCurve;
		motorcycleJumpFromRailMoveData.SplinePointOptions.AddRange(val.Points);
		motorcycleJumpFromRailMoveData.JumpSideDir = side;
		motorcycleJumpFromRailMoveData.GravityDir.DeepCopy(GravityUtils.Instance.GetGravityDirectForActor(ActorComp));
		motorcycleJumpFromRailMoveData.MoveUpdater = VehicleRailMoveUpdater;
		motorcycleJumpFromRailMoveData.MoveGetter = VehicleRailMoveGetter;
		PendingRailMoveDataQueue.Push((MotorcycleRailMoveDataBase)motorcycleJumpFromRailMoveData);
	}

	private void AddJumpAlongTargetRailMove(MotorcycleRailComponent railComp, bool bIsForward)
	{
		USplineComponent? railSplineComp = railComp.GetRailSplineComp();
		SplineCurve railSplineCurve = railComp.GetRailSplineCurve();
		ISplineType? railSplineData = railComp.GetRailSplineData();
		IMotorSlideSpline val = (IMotorSlideSpline)(object)((railSplineData is IMotorSlideSpline) ? railSplineData : null);
		if (railComp.GetRailMoveConfig() == null)
		{
			railComp.InitRailMoveConfig(GetRailMoveConfigUeData);
		}
		MotorcycleRailMoveConfig railMoveConfig = railComp.GetRailMoveConfig();
		if (railSplineComp == null || val == null || railMoveConfig == null || railSplineCurve == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
			instance.Warn((ELogModule)314, (ELogAuthor)40, "[MotorcycleRailMoveComponent] AddDirectlyEnterTargetRailMove失败", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		MotorcycleJumpAlongRailMoveData motorcycleJumpAlongRailMoveData = new MotorcycleJumpAlongRailMoveData(((EntityComponent)this).Entity, railComp);
		motorcycleJumpAlongRailMoveData.MoveConfig.DeepCopy(railMoveConfig);
		motorcycleJumpAlongRailMoveData.TargetSpline = railSplineCurve;
		motorcycleJumpAlongRailMoveData.TargetIsForward = bIsForward;
		motorcycleJumpAlongRailMoveData.GravityDir.DeepCopy(GravityUtils.Instance.GetGravityDirectForActor(ActorComp));
		motorcycleJumpAlongRailMoveData.MoveUpdater = VehicleRailMoveUpdater;
		motorcycleJumpAlongRailMoveData.MoveGetter = VehicleRailMoveGetter;
		PendingRailMoveDataQueue.Push((MotorcycleRailMoveDataBase)motorcycleJumpAlongRailMoveData);
		MotorcycleAccelerateAlongRailMoveData motorcycleAccelerateAlongRailMoveData = new MotorcycleAccelerateAlongRailMoveData(((EntityComponent)this).Entity, railComp);
		motorcycleAccelerateAlongRailMoveData.MoveConfig.DeepCopy(railMoveConfig);
		motorcycleAccelerateAlongRailMoveData.Spline = railSplineCurve;
		motorcycleAccelerateAlongRailMoveData.SplinePointOptions.AddRange(val.Points);
		motorcycleAccelerateAlongRailMoveData.MoveUpdater = VehicleRailMoveUpdater;
		motorcycleAccelerateAlongRailMoveData.MoveGetter = VehicleRailMoveGetter;
		PendingRailMoveDataQueue.Push((MotorcycleRailMoveDataBase)motorcycleAccelerateAlongRailMoveData);
	}

	private bool TrySwitchToSideRail(EMotorcycleSide side)
	{
		MotorcycleRailComponent motorcycleRailComponent = FindSideRailForSwitch(side);
		if (motorcycleRailComponent != null)
		{
			SetClearAllRailMove();
			AddSwitchTargetRailMove(motorcycleRailComponent);
			return true;
		}
		return false;
	}

	private bool TryJumpEnterRailMove()
	{
		MotorcycleRailComponent motorcycleRailComponent = FindRailAndDistForJumpEnter();
		if (motorcycleRailComponent != null)
		{
			AddJumpToTargetRailMove(motorcycleRailComponent);
			return true;
		}
		return false;
	}

	private bool TryJumpOffFromRail(EMotorcycleSide side)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		if (!IsInRailMoveMode)
		{
			return false;
		}
		if (CurrentRailMoveData == null || CurrentRailMoveData.IsFinishMove || !PendingRailMoveDataQueue.Empty)
		{
			return false;
		}
		if (!(CurrentRailMoveData is MotorcycleAccelerateAlongRailMoveData))
		{
			return false;
		}
		MotorcycleRailComponent relatedRail = CurrentRailMoveData.RelatedRail;
		if (relatedRail == null || (int)relatedRail.GetRailSplineType().GetValueOrDefault() != 11)
		{
			return false;
		}
		SetClearAllRailMove();
		AddJumpOffFromCurrentRailMove(relatedRail, side);
		return true;
	}

	private bool TryJumpAlongRail()
	{
		if (!IsInRailMoveMode || CurrentRailMoveData == null || CurrentRailMoveData.IsFinishMove || !(CurrentRailMoveData is MotorcycleAccelerateAlongRailMoveData motorcycleAccelerateAlongRailMoveData))
		{
			return false;
		}
		bool isMoveAlongSplineForward = motorcycleAccelerateAlongRailMoveData.GetIsMoveAlongSplineForward();
		MotorcycleRailComponent relatedRail = motorcycleAccelerateAlongRailMoveData.RelatedRail;
		if (relatedRail != null && relatedRail.GetRailMoveConfig() == null)
		{
			relatedRail.InitRailMoveConfig(GetRailMoveConfigUeData);
		}
		if (relatedRail != null && relatedRail.CheckIsRailCanJumpAlongAtDirection(VehicleRailMoveGetter, CurrentRailMoveData))
		{
			SetClearAllRailMove();
			AddJumpAlongTargetRailMove(relatedRail, isMoveAlongSplineForward);
			return true;
		}
		return false;
	}

	private void VehicleRailMoveUpdater(Vector? loc = null, Rotator? rot = null, Vector? vel = null, bool bSweep = false)
	{
		if (ActorComp == null)
		{
			return;
		}
		SundryModel.Instance.GetModuleDebugLevel("MotorRailMove");
		_ = 0;
		if (loc != null || rot != null)
		{
			Transform? vehicleRailMoveTransform = VehicleRailMoveTransform;
			Vector val = ((vehicleRailMoveTransform != null) ? vehicleRailMoveTransform.GetLocation() : null);
			if (VehicleRailMoveTransform == null)
			{
				VehicleRailMoveTransform = Transform.Create((IQuat)(object)ActorComp.ActorQuatProxy, (IVector)(object)ActorComp.ActorLocationProxy, (IVector)(object)Vector.OneVectorProxy);
			}
			if (loc != null && val != null && Vector.DistSquared(val, loc) > 250000.0)
			{
				if (SundryModel.Instance.GetModuleDebugLevel("MotorRailMove") > 0)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
					buffer[1] = ("OldLoc", val);
					buffer[2] = ("NewLoc", loc);
					buffer[3] = ("Dist", Vector.Dist(val, loc));
					instance.Error((ELogModule)314, (ELogAuthor)40, "[MotorcycleRailMoveComponent] VehicleRailMove too far!", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
					buffer2[0] = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
					buffer2[1] = ("OldLoc", val);
					buffer2[2] = ("NewLoc", loc);
					buffer2[3] = ("Dist", Vector.Dist(val, loc));
					instance2.Warn((ELogModule)314, (ELogAuthor)40, "[MotorcycleRailMoveComponent] VehicleRailMove too far!", (ReadOnlySpan<(string, object)>)buffer2);
				}
			}
			if (loc != null)
			{
				VehicleRailMoveTransform.SetLocation((IVector)(object)loc);
			}
			if (rot != null)
			{
				VehicleRailMoveTransform.SetRotation((IQuat)(object)rot.Quaternion((Quat)null));
			}
		}
		SweepWhenApplyVehicleRailMove = bSweep;
		if (vel != null)
		{
			if (VehicleRailMoveVelocity == null)
			{
				VehicleRailMoveVelocity = Vector.Create();
			}
			vel.GetClampedToSize(0.0, 3500.0, VehicleRailMoveVelocity);
			VehicleRailMoveVelocity.Equals(vel, 9.999999747378752E-05);
		}
	}

	private bool VehicleRailMoveGetter(Vector? outLoc = null, Rotator? outRot = null, Vector? outVel = null)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp == null)
		{
			return false;
		}
		if (outLoc != null)
		{
			Transform? vehicleRailMoveTransform = VehicleRailMoveTransform;
			outLoc.DeepCopy(((vehicleRailMoveTransform != null) ? vehicleRailMoveTransform.GetLocation() : null) ?? ActorComp.ActorLocationProxy);
		}
		if (outRot != null)
		{
			Transform? vehicleRailMoveTransform2 = VehicleRailMoveTransform;
			outRot.DeepCopy(((vehicleRailMoveTransform2 != null) ? vehicleRailMoveTransform2.GetRotation().Rotator((Rotator)null) : null) ?? ActorComp.ActorRotationProxy);
		}
		if (outVel != null)
		{
			MotorcycleRailMoveDataBase? currentRailMoveData = CurrentRailMoveData;
			if (currentRailMoveData != null && currentRailMoveData.GetVelocity(outVel))
			{
				return true;
			}
			TsBaseVehicle actor = ActorComp.Actor;
			UKuroVehicleMovementComponent val = ((actor != null) ? ((AKuroBaseVehicle)actor).VehicleMovementComponent : null);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				FVector velocity = ((UMovementComponent)val).Velocity;
				outVel.FromUeVector(ref velocity);
				return true;
			}
			AActor? owner = ActorComp.Owner;
			Nullable val2 = ((owner != null) ? new Nullable(owner.D_GetVelocity()) : ((Nullable)null));
			if (val2.HasValue)
			{
				FVectorDouble value = val2.Value;
				outVel.FromUeVector(ref value);
				return true;
			}
			return false;
		}
		return true;
	}

	private void StartAutoEnterRailCd(float intervel)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		StopDirectlyEnterRailCd();
		if (intervel < 20f || intervel > 180000f)
		{
			IsInDirectlyEnterRailCd = false;
			return;
		}
		DirectlyEnterRailCdHandle = TimerSystem.Instance.Delay((TTimerAction)((float delta) =>
		{
			IsInDirectlyEnterRailCd = false;
			StopDirectlyEnterRailCd();
		}), intervel, (Stat)null, (string)null, true, 1f);
		TimerHandle? directlyEnterRailCdHandle = DirectlyEnterRailCdHandle;
		if (directlyEnterRailCdHandle != null && directlyEnterRailCdHandle.Valid())
		{
			IsInDirectlyEnterRailCd = true;
		}
	}

	private void StopDirectlyEnterRailCd()
	{
		TimerHandle? directlyEnterRailCdHandle = DirectlyEnterRailCdHandle;
		if (directlyEnterRailCdHandle != null && directlyEnterRailCdHandle.Valid())
		{
			TimerSystem.Instance.Remove(DirectlyEnterRailCdHandle);
		}
		DirectlyEnterRailCdHandle = null;
	}

	public bool IsInNotAllowedSkill()
	{
		VehicleSkillComponent component = ((EntityComponent)this).Entity.GetComponent<VehicleSkillComponent>();
		if (component?.CurrentSkill == null)
		{
			return false;
		}
		int skillId = component.CurrentSkill.SkillId;
		if (CurrentRailMoveConfig.BasicRailMoveConfig.AllowUseSkillIds.Contains(skillId) || CurrentRailMoveConfig.JumpAlongRailConfig.SkillId == skillId || CurrentRailMoveConfig.SwitchRailConfig.SkillId == skillId || CurrentRailMoveConfig.JumpOffRailConfig.SkillId == skillId || CurrentRailMoveConfig.JumpToRailConfig.SkillId == skillId)
		{
			return false;
		}
		return true;
	}

	public void GmForceReloadRailMoveConfig()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		UpdateDefaultRailMoveConfig();
		foreach (MotorcycleRailComponent item in MotorcycleRailComponent.AllRailsThatPlayerInRange)
		{
			if ((int)item.GetRailSplineType().GetValueOrDefault() == 11 && item.GetRailMoveConfig() != null)
			{
				item.InitRailMoveConfig(GetRailMoveConfigUeData);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		MotorcycleRailMoveComponent motorcycleRailMoveComponent = (MotorcycleRailMoveComponent)(object)componentTemplate;
		IsInRailMoveMode = motorcycleRailMoveComponent.IsInRailMoveMode;
		if (motorcycleRailMoveComponent.CurrentRailMoveData == null)
		{
			CurrentRailMoveData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentRailMoveData), "CurrentRailMoveData"))
		{
			return false;
		}
		if (motorcycleRailMoveComponent.PendingRailMoveDataQueue != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PendingRailMoveDataQueue), "PendingRailMoveDataQueue"))
		{
			return false;
		}
		if (motorcycleRailMoveComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (motorcycleRailMoveComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (motorcycleRailMoveComponent.PerformComp == null)
		{
			PerformComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PerformComp), "PerformComp"))
		{
			return false;
		}
		if (motorcycleRailMoveComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (motorcycleRailMoveComponent.CueComp == null)
		{
			CueComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CueComp), "CueComp"))
		{
			return false;
		}
		if (motorcycleRailMoveComponent.BuffComp == null)
		{
			BuffComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffComp), "BuffComp"))
		{
			return false;
		}
		if (motorcycleRailMoveComponent.DebugMoveComp == null)
		{
			DebugMoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DebugMoveComp), "DebugMoveComp"))
		{
			return false;
		}
		IsInDirectlyEnterRailCd = motorcycleRailMoveComponent.IsInDirectlyEnterRailCd;
		if (motorcycleRailMoveComponent.DirectlyEnterRailCdHandle == null)
		{
			DirectlyEnterRailCdHandle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DirectlyEnterRailCdHandle), "DirectlyEnterRailCdHandle"))
		{
			return false;
		}
		if (motorcycleRailMoveComponent.CurrentRailComp == null)
		{
			CurrentRailComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentRailComp), "CurrentRailComp"))
		{
			return false;
		}
		if (motorcycleRailMoveComponent.DefaultRailMoveConfig != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DefaultRailMoveConfig), "DefaultRailMoveConfig"))
		{
			return false;
		}
		if (motorcycleRailMoveComponent.RailMoveConfigDataTable == null)
		{
			RailMoveConfigDataTable = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RailMoveConfigDataTable), "RailMoveConfigDataTable"))
		{
			return false;
		}
		if (motorcycleRailMoveComponent.RailMoveConfigUeDataCacheMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RailMoveConfigUeDataCacheMap), "RailMoveConfigUeDataCacheMap"))
		{
			return false;
		}
		LoadConfigHandle = motorcycleRailMoveComponent.LoadConfigHandle;
		if (motorcycleRailMoveComponent.CurrentCueHandleMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentCueHandleMap), "CurrentCueHandleMap"))
		{
			return false;
		}
		if (motorcycleRailMoveComponent.VehicleRailMoveTransform == null)
		{
			VehicleRailMoveTransform = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleRailMoveTransform), "VehicleRailMoveTransform"))
		{
			return false;
		}
		SweepWhenApplyVehicleRailMove = motorcycleRailMoveComponent.SweepWhenApplyVehicleRailMove;
		if (motorcycleRailMoveComponent.VehicleRailMoveVelocity == null)
		{
			VehicleRailMoveVelocity = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleRailMoveVelocity), "VehicleRailMoveVelocity"))
		{
			return false;
		}
		return true;
	}
}
