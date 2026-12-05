using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.Pawn.Controllers;

namespace CSharpScript.Game.NewWorld.SceneItem.Common.Component;

public class SceneItemTimeTrackControlComponent : EntityComponent
{
	public enum ESceneItemState
	{
		Born,
		Normal,
		Active,
		Destroy,
		Custom
	}

	private static readonly int PerformSeqTagId = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.运行"];

	private SceneItemActorComponent? ActorComp;

	private BaseTagComponent? TagComp;

	private SceneItemStateComponent? StateComp;

	private List<ITimelineControlGroup>? TimeControlConfigGroup;

	private TimerHandle? PerformSeqPauseTimerHandle;

	private float PerformSeqLastProgress;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object? param = args.GetP1<CreateEntityData>().GetParam<SceneItemTimeTrackControlComponent>();
		TimelineTrackControlComponent val = (TimelineTrackControlComponent)((param is TimelineTrackControlComponent) ? param : null);
		TimeControlConfigGroup = val.ControlGroups;
		return true;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		StateComp = ((EntityComponent)this).Entity.GetComponent<SceneItemStateComponent>();
		return true;
	}

	protected override void OnActivate()
	{
		PawnInteractNewComponent component = ((EntityComponent)this).Entity.GetComponent<PawnInteractNewComponent>();
		if (component == null)
		{
			return;
		}
		PawnInteractController interactController = component.GetInteractController();
		if (interactController == null)
		{
			return;
		}
		int num = 0;
		foreach (ITimelineControlGroup item in TimeControlConfigGroup)
		{
			AddDefaultInteractionOptions(interactController, num, item);
			num++;
		}
		if (!EventSystem.Instance.HasWithTarget((object)((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, (Delegate)new Action<int, bool>(OnSceneItemStateChange)))
		{
			EventSystem.Instance.AddWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnSceneItemStateChange);
		}
		if (StateComp.State != SceneItemStateComponent.ESceneItemState.Born)
		{
			OnSceneItemStateChange(StateComp.StateTagId, isReady: true);
		}
	}

	protected override bool OnEnd()
	{
		TimerHandle? performSeqPauseTimerHandle = PerformSeqPauseTimerHandle;
		if (performSeqPauseTimerHandle != null && performSeqPauseTimerHandle.Valid())
		{
			TimerSystem.Instance.Remove(PerformSeqPauseTimerHandle);
			PerformSeqPauseTimerHandle = null;
		}
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && tagComp.HasTag(PerformSeqTagId))
		{
			TagComp.RemoveTag(PerformSeqTagId);
		}
		if (EventSystem.Instance.HasWithTarget((object)((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, (Delegate)new Action<int, bool>(OnSceneItemStateChange)))
		{
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, (Delegate)new Action<int, bool>(OnSceneItemStateChange));
		}
		return true;
	}

	public ITimelineControlGroup? GetTimeTrackControlConfig(int index)
	{
		if (TimeControlConfigGroup.Count < index)
		{
			return null;
		}
		return TimeControlConfigGroup[index];
	}

	private void AddDefaultInteractionOptions(PawnInteractController interactController, int index, ITimelineControlGroup config)
	{
		ActionTimeTrackControl actionTimeTrackControl = new ActionTimeTrackControl
		{
			ConfigIndex = index,
			EntityId = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetCreatureDataId()
		};
		CommonInteractOption interactiveOption = interactController.GetInteractiveOption();
		interactController.AddClientInteractOption((ActionParams)(object)actionTimeTrackControl, config.Condition, (interactiveOption != null) ? ((IInteractOption)interactiveOption).DoIntactType : new Nullable((EDoInteract)0), tidContent: TimeControlConfigGroup[index].TidContent, isPlayerTurn: true, range: null, customOptionType: ECustomOptionType.None);
	}

	public List<ActionInfo>? GetTargetActions(EntityTimelineTrackCtxPb inActionInfo)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected I4, but got Unknown
		ITimelineControlGroup val = TimeControlConfigGroup[inActionInfo.GroupIndex];
		IControlPointEventConfig val2 = null;
		foreach (IControlPointEventConfig controlPointEvent in val.ControlPointEvents)
		{
			if (controlPointEvent.Index == inActionInfo.ControlPoint)
			{
				val2 = controlPointEvent;
				break;
			}
		}
		if (val2 == null)
		{
			return null;
		}
		List<ActionInfo> result = null;
		EntityTimelineEventType eventType = inActionInfo.EventType;
		switch ((int)eventType)
		{
		case 0:
			result = val2.LeftInEventActions;
			break;
		case 1:
			result = val2.LeftOutEventActions;
			break;
		case 2:
			result = val2.RightInEventActions;
			break;
		case 3:
			result = val2.RightOutEventActions;
			break;
		}
		return result;
	}

	private void OnSceneItemStateChange(int stateId, bool isReady)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(PerformSeqTagId);
		if (ActorComp == null || TagComp == null || !gameplayTagById.HasValue)
		{
			return;
		}
		if (StateComp.State == SceneItemStateComponent.ESceneItemState.Active)
		{
			if (!TagComp.HasTag(PerformSeqTagId))
			{
				TagComp.AddTag(PerformSeqTagId);
				ActorComp.SetActiveTagSequencePlaybackProgress(gameplayTagById.Value, PerformSeqLastProgress);
				ActorComp.PauseActiveTagSequence(gameplayTagById.Value);
			}
		}
		else if (TagComp.HasTag(PerformSeqTagId))
		{
			PerformSeqLastProgress = ActorComp.GetActiveTagSequencePlaybackProgress(gameplayTagById.Value).GetValueOrDefault();
			ActorComp.PauseActiveTagSequence(gameplayTagById.Value);
		}
	}

	public void PlayActiveSeqForDuration(bool bReverseFromConfig, float durationSec)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected Obj, but got Unknown
		Nullable performTag = GameplayTagUtils.GetGameplayTagById(PerformSeqTagId);
		if (ActorComp == null || TagComp == null || !performTag.HasValue)
		{
			return;
		}
		if (!ActorComp.GetActiveTagSequencePlaybackProgress(performTag.Value).HasValue)
		{
			if (TagComp.HasTag(PerformSeqTagId))
			{
				TagComp.RemoveTag(PerformSeqTagId);
			}
			TagComp.AddTag(PerformSeqTagId);
			ActorComp.SetActiveTagSequencePlaybackProgress(performTag.Value, PerformSeqLastProgress);
			ActorComp.PauseActiveTagSequence(performTag.Value);
		}
		TimerHandle? performSeqPauseTimerHandle = PerformSeqPauseTimerHandle;
		if (performSeqPauseTimerHandle != null && performSeqPauseTimerHandle.Valid())
		{
			TimerSystem.Instance.Remove(PerformSeqPauseTimerHandle);
			PerformSeqPauseTimerHandle = null;
		}
		if (durationSec == 0f)
		{
			return;
		}
		ActorComp.ResumeActiveTagSequence(performTag.Value, bReverseFromConfig);
		if (durationSec > 0f)
		{
			PerformSeqPauseTimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				ActorComp?.PauseActiveTagSequence(performTag.Value);
				PerformSeqPauseTimerHandle = null;
			}), durationSec * 1000f, (Stat)null, (string)null, true, 1f);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemTimeTrackControlComponent sceneItemTimeTrackControlComponent = (SceneItemTimeTrackControlComponent)(object)componentTemplate;
		if (sceneItemTimeTrackControlComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (sceneItemTimeTrackControlComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (sceneItemTimeTrackControlComponent.StateComp == null)
		{
			StateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateComp), "StateComp"))
		{
			return false;
		}
		if (sceneItemTimeTrackControlComponent.TimeControlConfigGroup == null)
		{
			TimeControlConfigGroup = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TimeControlConfigGroup), "TimeControlConfigGroup"))
		{
			return false;
		}
		if (sceneItemTimeTrackControlComponent.PerformSeqPauseTimerHandle == null)
		{
			PerformSeqPauseTimerHandle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PerformSeqPauseTimerHandle), "PerformSeqPauseTimerHandle"))
		{
			return false;
		}
		PerformSeqLastProgress = sceneItemTimeTrackControlComponent.PerformSeqLastProgress;
		return true;
	}
}
