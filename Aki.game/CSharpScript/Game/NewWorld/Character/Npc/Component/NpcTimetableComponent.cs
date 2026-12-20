using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.LevelAi.BehaviorTree;
using CSharpScript.Game.NewWorld.Character.Npc.Controller;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Npc.Component;

public class NpcTimetableComponent : EntityComponent
{
	protected CharacterActorComponent? ActorComp;

	protected CharacterAiComponent? AiComp;

	protected CharacterPatrolComponent? PatrolComp;

	protected BasePerformComponent? PerformComp;

	protected bool IsEventAdded;

	protected long CreatureId;

	protected bool IsBehaviorTreeRunning;

	protected TimetableConfigData? CurTimetableData;

	protected string CurrentSelectedBTPath = "";

	protected TimerHandle? DelaySwitchHandle;

	protected TimetableSavedData? LastSavedData;

	protected PatrolSavedData? LastSavedPatrolData;

	protected bool LastSavedPatrolIsAiSpline;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(CharacterActorComponent),
		typeof(CharacterAiComponent)
	};

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		CreatureId = component.GetCreatureDataId();
		return true;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		AiComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterAiComponent>();
		PatrolComp = ((EntityComponent)this).Entity.GetComponent<CharacterPatrolComponent>();
		PerformComp = ((EntityComponent)this).Entity.GetComponent<BasePerformComponent>();
		AddEvents();
		return true;
	}

	protected override void OnActivate()
	{
		TimetableConfigData timeScheduleByCreatureId = NpcTimetableController.Instance.GetTimeScheduleByCreatureId(CreatureId);
		if (timeScheduleByCreatureId != null)
		{
			SwitchTimetable(timeScheduleByCreatureId, "Activate");
		}
	}

	protected override bool OnClear()
	{
		RemoveEvents();
		TimerHandle? delaySwitchHandle = DelaySwitchHandle;
		if (delaySwitchHandle != null)
		{
			delaySwitchHandle.Remove();
		}
		DelaySwitchHandle = null;
		SendTimetableSavedDataToExternal();
		return true;
	}

	protected void AddEvents()
	{
		if (!IsEventAdded)
		{
			IsEventAdded = true;
			EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnRunBehaviorTree, OnRunBehaviorTree);
			EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnBeforeAiDisable, OnBeforeAiDisable);
			EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnAiEnable, OnAiEnable);
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnPatrolStart, (Delegate)new Action<int>(OnPatrolStartOrResume));
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnPatrolResume, (Delegate)new Action<int>(OnPatrolStartOrResume));
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnPatrolPause, (Delegate)new Action<int>(OnPatrolPauseOrStop));
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnPatrolStop, (Delegate)new Action<int>(OnPatrolPauseOrStop));
		}
	}

	protected void RemoveEvents()
	{
		if (IsEventAdded)
		{
			IsEventAdded = false;
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnRunBehaviorTree, OnRunBehaviorTree);
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnBeforeAiDisable, OnBeforeAiDisable);
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnAiEnable, OnAiEnable);
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnPatrolStart, (Delegate)new Action<int>(OnPatrolStartOrResume));
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnPatrolResume, (Delegate)new Action<int>(OnPatrolStartOrResume));
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnPatrolPause, (Delegate)new Action<int>(OnPatrolPauseOrStop));
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnPatrolStop, (Delegate)new Action<int>(OnPatrolPauseOrStop));
		}
	}

	protected void OnRunBehaviorTree()
	{
		bool flag = TryLoadTimetableSavedData();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		ref(string, object) reference = ref buffer[0];
		CharacterActorComponent? actorComp = ActorComp;
		object item;
		if (actorComp == null)
		{
			item = null;
		}
		else
		{
			TsBaseCharacter actor = actorComp.Actor;
			item = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
		}
		reference = ("EntityName", item);
		buffer[1] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer[2] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
		buffer[3] = ("LoadSavedDataResult", flag);
		instance.Info((ELogModule)27, (ELogAuthor)116, "[OnRunBehaviorTree链路] NpcTimetableComponent处理完成", (ReadOnlySpan<(string, object)>)buffer);
		IsBehaviorTreeRunning = true;
	}

	protected void OnBeforeAiDisable()
	{
		TrySaveTimetableSavedData();
		IsBehaviorTreeRunning = false;
	}

	protected void OnAiEnable()
	{
		LastSavedData = null;
		IsBehaviorTreeRunning = true;
	}

	protected void OnPatrolStartOrResume(int splineId)
	{
		if (!IsBehaviorTreeRunning)
		{
			LastSavedPatrolData = null;
			LastSavedPatrolIsAiSpline = false;
		}
	}

	protected void OnPatrolPauseOrStop(int splineId)
	{
		if (!IsBehaviorTreeRunning)
		{
			TimetableConfigData? curTimetableData = CurTimetableData;
			if (curTimetableData != null && curTimetableData.SplineId == splineId)
			{
				LastSavedPatrolData = PatrolComp?.SavePatrolData();
				LastSavedPatrolIsAiSpline = false;
			}
		}
	}

	protected bool TrySaveTimetableSavedData()
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		if (CurTimetableData == null)
		{
			return false;
		}
		LastSavedPatrolData = PatrolComp?.SavePatrolData();
		LastSavedPatrolIsAiSpline = IsBehaviorTreeRunning;
		CharacterAiComponent? aiComp = AiComp;
		if (aiComp != null)
		{
			UBrainComponent brainComponent = ((AAIController)aiComp.TsAiController).BrainComponent;
			if (((brainComponent != null) ? new bool?(((UnrealObject)brainComponent).IsValid()) : ((bool?)null)) == true)
			{
				if (CurrentSelectedBTPath != AiComp.CurrentAiBehaviorTree)
				{
					return false;
				}
				UBrainComponent brainComponent2 = ((AAIController)AiComp.TsAiController).BrainComponent;
				UBehaviorTreeComponent val = (UBehaviorTreeComponent)(object)((brainComponent2 is UBehaviorTreeComponent) ? brainComponent2 : null);
				if (val == null)
				{
					return false;
				}
				FBtSaveLoadRecord btRecord = new FBtSaveLoadRecord();
				if (!UKuroAILibrary.SaveBehaviorTreeNodeInfoWithSubtree(val, ref btRecord))
				{
					return true;
				}
				TimetableSavedData timetableSavedData = new TimetableSavedData(CurTimetableData);
				timetableSavedData.BehaviorTreeData.Path = AiComp.CurrentAiBehaviorTree;
				timetableSavedData.BehaviorTreeData.BtRecord = btRecord;
				timetableSavedData.PatrolData = LastSavedPatrolData?.DeepCopy();
				timetableSavedData.SavedSelectedBTPath = CurrentSelectedBTPath;
				LastSavedData = timetableSavedData;
				return true;
			}
		}
		return false;
	}

	public bool CanLoadTimetableSavedData()
	{
		if (CurTimetableData == null)
		{
			return false;
		}
		CharacterAiComponent? aiComp = AiComp;
		if (aiComp != null)
		{
			UBrainComponent brainComponent = ((AAIController)aiComp.TsAiController).BrainComponent;
			if (((brainComponent != null) ? new bool?(((UnrealObject)brainComponent).IsValid()) : ((bool?)null)) == true)
			{
				if (!(((AAIController)AiComp.TsAiController).BrainComponent is UBehaviorTreeComponent))
				{
					return false;
				}
				TimetableSavedData timetableSavedData = NpcTimetableController.Instance.GetTimetableSavedData(CreatureId);
				if (timetableSavedData == null || !timetableSavedData.IsValid())
				{
					return false;
				}
				if (timetableSavedData.BehaviorTreeData.Path != AiComp.CurrentAiBehaviorTree)
				{
					return false;
				}
				return true;
			}
		}
		return false;
	}

	protected bool TryLoadTimetableSavedData()
	{
		if (!CanLoadTimetableSavedData())
		{
			NpcTimetableController.Instance.ClearTimetableSavedData(CreatureId, "NoNeedLoad");
			return false;
		}
		TimetableSavedData timetableSavedData = NpcTimetableController.Instance.GetTimetableSavedData(CreatureId);
		LoadBehaviorSavedData(timetableSavedData.BehaviorTreeData);
		PatrolComp?.LoadPatrolData(timetableSavedData.PatrolData);
		return true;
	}

	protected void LoadBehaviorSavedData(BehaviorTreeSavedData savedData)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		if (savedData.IsValid())
		{
			UBrainComponent brainComponent = ((AAIController)AiComp.TsAiController).BrainComponent;
			FBtSaveLoadRecordItem val = savedData.ConsumeRecord();
			UKuroAILibrary.LoadBehaviorTreeNodeInfoFromRecordItem((UBehaviorTreeComponent)brainComponent, ref val);
			if (!savedData.IsValid())
			{
				NpcTimetableController.Instance.ClearTimetableSavedData(CreatureId, "NoNextRecord");
			}
		}
	}

	protected void SendTimetableSavedDataToExternal()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		if (CurTimetableData == null)
		{
			return;
		}
		if (LastSavedData != null && LastSavedData.TimetableConfig == CurTimetableData)
		{
			NpcTimetableController.Instance.SaveTimetableSavedData(CreatureId, LastSavedData);
		}
		PatrolSavedData? lastSavedPatrolData = LastSavedPatrolData;
		if (lastSavedPatrolData != null)
		{
			_ = lastSavedPatrolData.SplineId;
			if (true && LastSavedPatrolData.State == EPatrolState.PatrolMove)
			{
				long creatureDataId = ActorComp.CreatureData.GetCreatureDataId();
				SplinePositionUpdateRequest val = SplinePositionUpdateRequest.Create();
				InstanceDungeon value = GameModeModel.Instance.InstanceDungeon.Value;
				val.InstId = value.Id;
				val.SplineId = LastSavedPatrolData.SplineId;
				val.SplineIdx = LastSavedPatrolData.PointId;
				val.Dir = LastSavedPatrolData.Direction;
				val.EntityId = MathUtils.Instance.NumberToLong(creatureDataId);
				val.SplineType = (NpcTimeScheduleSplineType)(LastSavedPatrolIsAiSpline ? 1 : 0);
				Net.Instance.Call((ERequestMessageId)16709, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
			}
		}
	}

	public void SwitchTimetable(TimetableConfigData timetableData, string reason = "", bool bDelay = false)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		TimerHandle? delaySwitchHandle = DelaySwitchHandle;
		if (delaySwitchHandle != null)
		{
			delaySwitchHandle.Remove();
		}
		DelaySwitchHandle = null;
		float num = (bDelay ? NpcTimetableController.Instance.GetMaxDelaySwitchTime() : 0f);
		float num2 = MathUtils.Instance.GetRandomFloatNumber(0f, num) * 1000f;
		if (num2 < 20f)
		{
			SwitchTimetableInternal(timetableData);
			return;
		}
		DelaySwitchHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			DelaySwitchHandle = null;
			SwitchTimetableInternal(timetableData);
		}), num2, (Stat)null, (string)null, true, 1f);
	}

	protected void SwitchTimetableInternal(TimetableConfigData timetableData)
	{
		CurTimetableData = timetableData;
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnNpcSwitchTimetable);
		string selectedBTPath = timetableData.BehaviorTreePath;
		bool selectCommonBT = false;
		string text = BehaviorTreeDefines.TryGetBtPathFromOverrideConfig(timetableData.CommonBtOverride);
		if (!string.IsNullOrEmpty(text))
		{
			selectedBTPath = text;
			selectCommonBT = true;
		}
		CurrentSelectedBTPath = selectedBTPath;
		TimetableSavedData timetableSavedData = NpcTimetableController.Instance.GetTimetableSavedData(CreatureId);
		if (timetableData.SplineId == 0 || timetableSavedData?.BehaviorTreeData.Path == selectedBTPath)
		{
			if (selectCommonBT)
			{
				AiComp?.ChangeAiBehaviorTreeByCommonBt(timetableData.CommonBtOverride);
			}
			else
			{
				AiComp?.ChangeAiBehaviorTree(selectedBTPath);
			}
			AiComp?.TrySetLevelAiController();
			return;
		}
		AiComp?.DisableAi("NpcTimetableComp.SwitchTimetable");
		Action<ELevelEventState> onPatrolEndHandle = (ELevelEventState result) =>
		{
			AiComp?.EnableAi("NpcTimetableComp.SwitchTimetable");
			if (result == ELevelEventState.Success)
			{
				if (selectCommonBT)
				{
					AiComp?.ChangeAiBehaviorTreeByCommonBt(timetableData.CommonBtOverride);
				}
				else
				{
					AiComp?.ChangeAiBehaviorTree(selectedBTPath);
				}
				AiComp?.TrySetLevelAiController();
			}
		};
		IStartMoveParams param = new IStartMoveParams
		{
			SplineId = timetableData.SplineId,
			Context = "SwitchTimetable",
			DebugMode = false,
			StartMode = EPatrolStartMode.NearestPoint,
			ReturnFalseWhenNavigationFailed = false,
			OnPatrolEndHandle = onPatrolEndHandle
		};
		PerformComp?.PerformStartMove(EPerformMode.Ecology, param);
	}

	public void StopTimetable(string reason = "", bool bDelay = false)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		if (CurTimetableData == null)
		{
			return;
		}
		TimerHandle? delaySwitchHandle = DelaySwitchHandle;
		if (delaySwitchHandle != null)
		{
			delaySwitchHandle.Remove();
		}
		DelaySwitchHandle = null;
		float num = (bDelay ? NpcTimetableController.Instance.GetMaxDelaySwitchTime() : 0f);
		float num2 = MathUtils.Instance.GetRandomFloatNumber(0f, num) * 1000f;
		if (num2 < 20f)
		{
			StopTimetableInternal();
			return;
		}
		DelaySwitchHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			DelaySwitchHandle = null;
			StopTimetableInternal();
		}), num2, (Stat)null, (string)null, true, 1f);
	}

	public void InterruptTimetableSpline(string reason = "")
	{
		int num = CurTimetableData?.SplineId ?? 0;
		if (num == 0)
		{
			return;
		}
		CharacterPatrolComponent? patrolComp = PatrolComp;
		if (patrolComp != null && patrolComp.GetCurrentPatrolSplineId() == num)
		{
			TimerHandle? delaySwitchHandle = DelaySwitchHandle;
			if (delaySwitchHandle != null)
			{
				delaySwitchHandle.Remove();
			}
			DelaySwitchHandle = null;
			PerformComp?.PerformStopMove(EPerformMode.Ecology, new IStopMoveParams
			{
				SplineId = num,
				Context = reason
			});
			AiComp?.EnableAi("NpcTimetableComp.SwitchTimetable");
		}
	}

	private void StopTimetableInternal()
	{
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnNpcStopTimetable);
		int splineId = CurTimetableData?.SplineId ?? 0;
		CurTimetableData = null;
		CurrentSelectedBTPath = "";
		PerformComp?.PerformStopMove(EPerformMode.Ecology, new IStopMoveParams
		{
			SplineId = splineId,
			Context = "StopTimetable"
		});
		AiComp?.EnableAi("NpcTimetableComp.SwitchTimetable");
		CharacterAiComponent? aiComp = AiComp;
		if (aiComp != null && !aiComp.TrySetLevelAIBehaviorTree())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			buffer[1] = ("EntityID", ((ObjectBase)((EntityComponent)this).Entity).Id);
			instance.Warn((ELogModule)98, (ELogAuthor)116, "[NpcTimetable] 回退Levelai失败", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		NpcTimetableComponent npcTimetableComponent = (NpcTimetableComponent)(object)componentTemplate;
		if (npcTimetableComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (npcTimetableComponent.AiComp == null)
		{
			AiComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AiComp), "AiComp"))
		{
			return false;
		}
		if (npcTimetableComponent.PatrolComp == null)
		{
			PatrolComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PatrolComp), "PatrolComp"))
		{
			return false;
		}
		if (npcTimetableComponent.PerformComp == null)
		{
			PerformComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PerformComp), "PerformComp"))
		{
			return false;
		}
		IsEventAdded = npcTimetableComponent.IsEventAdded;
		CreatureId = npcTimetableComponent.CreatureId;
		IsBehaviorTreeRunning = npcTimetableComponent.IsBehaviorTreeRunning;
		if (npcTimetableComponent.CurTimetableData == null)
		{
			CurTimetableData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurTimetableData), "CurTimetableData"))
		{
			return false;
		}
		CurrentSelectedBTPath = npcTimetableComponent.CurrentSelectedBTPath;
		if (npcTimetableComponent.DelaySwitchHandle == null)
		{
			DelaySwitchHandle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DelaySwitchHandle), "DelaySwitchHandle"))
		{
			return false;
		}
		if (npcTimetableComponent.LastSavedData == null)
		{
			LastSavedData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastSavedData), "LastSavedData"))
		{
			return false;
		}
		if (npcTimetableComponent.LastSavedPatrolData == null)
		{
			LastSavedPatrolData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastSavedPatrolData), "LastSavedPatrolData"))
		{
			return false;
		}
		LastSavedPatrolIsAiSpline = npcTimetableComponent.LastSavedPatrolIsAiSpline;
		return true;
	}
}
