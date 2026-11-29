using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.Pawn.Component;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemBeamReceiveComponent : EntityComponent
{
	private enum ECastingState
	{
		NotCasting,
		Casting,
		WaitingCompleteCondition,
		Complete
	}

	private static readonly int CASTING_PERFORM_TAG = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.光线接收中"];

	private static readonly int STOP_CASTING_PERFORM_TAG = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.光线离开中"];

	private BeamReceiveComponent? Config;

	private CreatureDataComponent? CreatureDataComp;

	private SceneItemActorComponent? ActorComp;

	private LevelTagComponent? TagComp;

	private ECastingState CastingState;

	private float ReceiveDurationMs;

	private TimerHandle? ReceiveTimerHandle;

	private EntityHandle? BeamCastInstigator;

	private SceneItemBeamCastComponent? BeamCastComp;

	private AActor? CanReceiveBeamActor;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		object? param = args.GetP1<CreateEntityData>().GetParam<SceneItemBeamReceiveComponent>();
		BeamReceiveComponent val = (BeamReceiveComponent)((param is BeamReceiveComponent) ? param : null);
		if (val == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)76, (ELogAuthor)40, "[BeamReceiveComp] 组件配置缺失", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		Config = val;
		ReceiveDurationMs = Config.Duration * 1000f;
		return true;
	}

	protected override void OnActivate()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<LevelTagComponent>();
		if (!ActorComp.GetIsSceneInteractionLoadCompleted())
		{
			EventSystem.Instance.OnceWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionShowCompleted, new Action(OnSceneInteractionLoadCompleted));
		}
		else
		{
			OnSceneInteractionLoadCompleted();
		}
		EventSystem.Instance.AddWithTarget<EntityHandle>(((EntityComponent)this).Entity, EEventName.BeamCastStart, OnStartReceiveBeam);
		EventSystem.Instance.AddWithTarget<EntityHandle>(((EntityComponent)this).Entity, EEventName.BeamCastStop, OnStopReceiveBeam);
	}

	private void OnSceneInteractionLoadCompleted()
	{
		BeamReceiveComponent? config = Config;
		if (((config != null) ? config.ReceiveTarget : null) != null)
		{
			AActor referenceActor = ActorComp.GetReferenceActor(Config.ReceiveTarget);
			if (referenceActor == null || !((UnrealObject)referenceActor).IsValid())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", CreatureDataComp?.GetPbDataId());
				buffer[1] = ("CreatureDataId", CreatureDataComp?.GetCreatureDataId());
				buffer[2] = ("ReceiveTarget", Config.ReceiveTarget);
				instance.Warn((ELogModule)76, (ELogAuthor)94, "[BeamReceiveComp] 限定光线接收对象不存在，将不设置接收对象限制", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				CanReceiveBeamActor = referenceActor;
			}
		}
	}

	protected override bool OnEnd()
	{
		if (EventSystem.Instance.HasWithTarget<EntityHandle>(((EntityComponent)this).Entity, EEventName.BeamCastStart, OnStartReceiveBeam))
		{
			EventSystem.Instance.RemoveWithTarget<EntityHandle>(((EntityComponent)this).Entity, EEventName.BeamCastStart, OnStartReceiveBeam);
		}
		if (EventSystem.Instance.HasWithTarget<EntityHandle>(((EntityComponent)this).Entity, EEventName.BeamCastStop, OnStopReceiveBeam))
		{
			EventSystem.Instance.RemoveWithTarget<EntityHandle>(((EntityComponent)this).Entity, EEventName.BeamCastStop, OnStopReceiveBeam);
		}
		if (EventSystem.Instance.HasWithTarget(((EntityComponent)this).Entity, EEventName.BeamCastActorChange, OnBeamCastActorChange))
		{
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.BeamCastActorChange, OnBeamCastActorChange);
		}
		BeamCastComp = null;
		CanReceiveBeamActor = null;
		return true;
	}

	protected override void OnChangeTimeDilation(float timeDilation)
	{
		if (ReceiveTimerHandle == null || !TimerSystem.Instance.Has(ReceiveTimerHandle))
		{
			return;
		}
		float num = ((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>()?.CurrentTimeScale ?? 1f;
		float num2 = timeDilation * num;
		if (num2 == 0f)
		{
			if (!TimerSystem.Instance.IsPause(ReceiveTimerHandle))
			{
				TimerSystem.Instance.Pause(ReceiveTimerHandle, (string)null);
			}
		}
		else if (num2 > 0f)
		{
			if (TimerSystem.Instance.IsPause(ReceiveTimerHandle))
			{
				TimerSystem.Instance.Resume(ReceiveTimerHandle);
			}
			TimerSystem.Instance.ChangeDilation(ReceiveTimerHandle, num2, (string)null);
		}
	}

	private void ChangePerformByState(ECastingState castingState)
	{
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		switch (castingState)
		{
		case ECastingState.NotCasting:
		{
			LevelTagComponent? tagComp3 = TagComp;
			if (tagComp3 != null && tagComp3.HasTag(CASTING_PERFORM_TAG))
			{
				TagComp?.RemoveTag(CASTING_PERFORM_TAG);
			}
			LevelTagComponent? tagComp4 = TagComp;
			if (tagComp4 == null || !tagComp4.HasTag(STOP_CASTING_PERFORM_TAG))
			{
				TagComp?.AddTag(STOP_CASTING_PERFORM_TAG);
			}
			ActorComp?.SetActiveTagSequencePlaybackProgress(GameplayTagUtils.GetGameplayTagById(CASTING_PERFORM_TAG).Value, 1f);
			break;
		}
		case ECastingState.Casting:
		{
			LevelTagComponent? tagComp5 = TagComp;
			if (tagComp5 != null && tagComp5.HasTag(STOP_CASTING_PERFORM_TAG))
			{
				TagComp?.RemoveTag(STOP_CASTING_PERFORM_TAG);
			}
			LevelTagComponent? tagComp6 = TagComp;
			if (tagComp6 == null || !tagComp6.HasTag(CASTING_PERFORM_TAG))
			{
				TagComp?.AddTag(CASTING_PERFORM_TAG);
			}
			ActorComp?.SetActiveTagSequenceDurationTime(GameplayTagUtils.GetGameplayTagById(CASTING_PERFORM_TAG).Value, Config.Duration);
			ActorComp?.SetActiveTagSequencePlaybackProgress(GameplayTagUtils.GetGameplayTagById(CASTING_PERFORM_TAG).Value, 0f);
			break;
		}
		case ECastingState.Complete:
		{
			ActorComp?.SetActiveTagSequencePlaybackProgress(GameplayTagUtils.GetGameplayTagById(CASTING_PERFORM_TAG).Value, 1f);
			LevelTagComponent? tagComp = TagComp;
			if (tagComp != null && tagComp.HasTag(CASTING_PERFORM_TAG))
			{
				TagComp?.RemoveTag(CASTING_PERFORM_TAG);
			}
			LevelTagComponent? tagComp2 = TagComp;
			if (tagComp2 != null && tagComp2.HasTag(STOP_CASTING_PERFORM_TAG))
			{
				TagComp?.RemoveTag(STOP_CASTING_PERFORM_TAG);
			}
			break;
		}
		case ECastingState.WaitingCompleteCondition:
			break;
		}
	}

	private void OnStartReceiveBeam(EntityHandle instigator)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		EOnlineInteractType entityOnlineInteractType = CreatureDataComp.GetEntityOnlineInteractType();
		if (!LevelGamePlayController.Instance.MultiplayerLimitTypeCheck(entityOnlineInteractType) || CastingState == ECastingState.Casting)
		{
			return;
		}
		BeamCastInstigator = instigator;
		EntityHandle? beamCastInstigator = BeamCastInstigator;
		object obj;
		if (beamCastInstigator == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = beamCastInstigator.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<SceneItemBeamCastComponent>() : null);
		}
		SceneItemBeamCastComponent sceneItemBeamCastComponent = (SceneItemBeamCastComponent)obj;
		if (sceneItemBeamCastComponent != null)
		{
			BeamCastComp = sceneItemBeamCastComponent;
		}
		if (CanReceiveBeamActor != null)
		{
			if (CheckCastingActor())
			{
				OnStartReceiveBeamInternal();
			}
			if (!EventSystem.Instance.HasWithTarget(((EntityComponent)this).Entity, EEventName.BeamCastActorChange, OnBeamCastActorChange))
			{
				EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.BeamCastActorChange, OnBeamCastActorChange);
			}
		}
		else
		{
			OnStartReceiveBeamInternal();
		}
	}

	private void OnStartReceiveBeamInternal()
	{
		if (CastingState != ECastingState.Complete)
		{
			CastingState = ECastingState.Casting;
			ChangePerformByState(ECastingState.Casting);
			RequestBeamReceiveAction((EntityBeamReceiveType)0);
			BeamReceiveComponent? config = Config;
			if (((config != null) ? config.ReceiveCondition : null) != null)
			{
				CastingState = ECastingState.WaitingCompleteCondition;
			}
			else
			{
				OnCompleteReceiveBeam();
			}
			if (BeamCastComp != null)
			{
				EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.BeamReflectStart);
			}
		}
	}

	private void OnBeamCastActorChange()
	{
		if (CanReceiveBeamActor != null && BeamCastComp != null)
		{
			bool flag = CanReceiveBeamActor == BeamCastComp.GetBeamCastingActor(0);
			if (flag && CastingState == ECastingState.NotCasting)
			{
				OnStartReceiveBeamInternal();
			}
			else if (!flag && CastingState != ECastingState.NotCasting)
			{
				StopReceiveBeamInternal(beamLeave: false, needRequest: true, BeamCastInstigator);
			}
		}
	}

	private void OnStopReceiveBeam(EntityHandle instigator)
	{
		StopReceiveBeamInternal(beamLeave: true, needRequest: true, instigator);
	}

	private void StopReceiveBeamInternal(bool beamLeave, bool needRequest, EntityHandle instigator)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		EOnlineInteractType entityOnlineInteractType = CreatureDataComp.GetEntityOnlineInteractType();
		if (!LevelGamePlayController.Instance.MultiplayerLimitTypeCheck(entityOnlineInteractType) || CastingState == ECastingState.NotCasting)
		{
			return;
		}
		CastingState = ECastingState.NotCasting;
		ChangePerformByState(ECastingState.NotCasting);
		if (ReceiveTimerHandle != null && TimerSystem.Instance.Has(ReceiveTimerHandle))
		{
			TimerSystem.Instance.Remove(ReceiveTimerHandle);
		}
		if (beamLeave)
		{
			if (EventSystem.Instance.HasWithTarget(((EntityComponent)this).Entity, EEventName.BeamCastActorChange, OnBeamCastActorChange))
			{
				EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.BeamCastActorChange, OnBeamCastActorChange);
			}
			BeamCastComp = null;
			BeamCastInstigator = null;
		}
		ReceiveTimerHandle = null;
		if (needRequest)
		{
			RequestBeamReceiveAction((EntityBeamReceiveType)2);
		}
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.BeamReflectStop);
	}

	private void OnCompleteReceiveBeam()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		if (CastingState == ECastingState.Complete)
		{
			return;
		}
		if (ReceiveDurationMs == 0f)
		{
			OnCompleteReceiveBeamInternal(BeamCastInstigator);
		}
		else
		{
			if (ReceiveTimerHandle != null && TimerSystem.Instance.Has(ReceiveTimerHandle))
			{
				return;
			}
			ReceiveTimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				OnCompleteReceiveBeamInternal(BeamCastInstigator);
			}), ReceiveDurationMs, (Stat)null, (string)null, true, 1f);
			if (ReceiveTimerHandle != null)
			{
				float num = ((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>()?.CurrentTimeScale ?? 1f;
				float num2 = ((EntityComponent)this).TimeDilation * num;
				if (num2 == 0f)
				{
					TimerSystem.Instance.Pause(ReceiveTimerHandle, (string)null);
				}
				else if (num2 > 0f)
				{
					TimerSystem.Instance.ChangeDilation(ReceiveTimerHandle, num2, (string)null);
				}
			}
		}
	}

	private void OnCompleteReceiveBeamInternal(EntityHandle instigator)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		EOnlineInteractType entityOnlineInteractType = CreatureDataComp.GetEntityOnlineInteractType();
		if (LevelGamePlayController.Instance.MultiplayerLimitTypeCheck(entityOnlineInteractType))
		{
			CastingState = ECastingState.Complete;
			ChangePerformByState(ECastingState.Complete);
			if (ReceiveTimerHandle != null && TimerSystem.Instance.Has(ReceiveTimerHandle))
			{
				TimerSystem.Instance.Remove(ReceiveTimerHandle);
			}
			ReceiveTimerHandle = null;
			RequestBeamReceiveAction((EntityBeamReceiveType)1);
		}
	}

	public void OnNotifyBeamReceive(BeamReceiveNotify notify)
	{
		if (notify.IsSatisfied)
		{
			if (CheckCastingActor())
			{
				OnCompleteReceiveBeam();
			}
		}
		else
		{
			StopReceiveBeamInternal(beamLeave: false, needRequest: false, BeamCastInstigator);
			CastingState = ECastingState.WaitingCompleteCondition;
		}
	}

	private void RequestBeamReceiveAction(EntityBeamReceiveType actionType)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		EntityBeamReceiveRequest val = EntityBeamReceiveRequest.Create();
		val.EntityId = CreatureDataComp.GetCreatureDataId();
		val.ReceiveType = actionType;
		Net.Instance.Call((ERequestMessageId)19603, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			EntityBeamReceiveResponse val2 = (EntityBeamReceiveResponse)msg;
			if (val2 == null || (int)val2.ErrorCode != 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", CreatureDataComp?.GetPbDataId());
				buffer[1] = ("CreatureDataId", CreatureDataComp?.GetCreatureDataId());
				buffer[2] = ("EntityBeamReceiveType", actionType);
				buffer[3] = ("Response", val2);
				instance.Warn((ELogModule)76, (ELogAuthor)40, "[BeamReceiveComp] 请求执行光线接收行为出错", (ReadOnlySpan<(string, object)>)buffer);
			}
		}), 0);
	}

	private bool CheckCastingActor()
	{
		if (BeamCastComp == null)
		{
			return false;
		}
		return BeamCastComp.GetBeamCastingActor(0) == CanReceiveBeamActor;
	}

	public List<ActionInfo>? GetBeamReceiveActions(EntityBeamReceiveType receiveType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		switch ((int)receiveType)
		{
		case 0:
		{
			BeamReceiveComponent? config3 = Config;
			if (config3 == null)
			{
				return null;
			}
			return config3.BeginActions;
		}
		case 1:
		{
			BeamReceiveComponent? config2 = Config;
			if (config2 == null)
			{
				return null;
			}
			return config2.CompleteActions;
		}
		case 2:
		{
			BeamReceiveComponent? config = Config;
			if (config == null)
			{
				return null;
			}
			return config.StopActions;
		}
		default:
			return null;
		}
	}

	public Vector? GetBeamReceiveDirection()
	{
		if (BeamCastComp == null)
		{
			return null;
		}
		return BeamCastComp.GetBeamCastWorldDir(0);
	}

	public Vector? GetBeamReceiveEndPoint()
	{
		if (BeamCastComp == null)
		{
			return null;
		}
		return BeamCastComp.GetBeamCastEndPoint(0);
	}

	public bool CanReceiveBeam()
	{
		return CastingState != ECastingState.NotCasting;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemBeamReceiveComponent sceneItemBeamReceiveComponent = (SceneItemBeamReceiveComponent)(object)componentTemplate;
		if (sceneItemBeamReceiveComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		if (sceneItemBeamReceiveComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (sceneItemBeamReceiveComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (sceneItemBeamReceiveComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		CastingState = sceneItemBeamReceiveComponent.CastingState;
		ReceiveDurationMs = sceneItemBeamReceiveComponent.ReceiveDurationMs;
		if (sceneItemBeamReceiveComponent.ReceiveTimerHandle == null)
		{
			ReceiveTimerHandle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ReceiveTimerHandle), "ReceiveTimerHandle"))
		{
			return false;
		}
		if (sceneItemBeamReceiveComponent.BeamCastInstigator == null)
		{
			BeamCastInstigator = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BeamCastInstigator), "BeamCastInstigator"))
		{
			return false;
		}
		if (sceneItemBeamReceiveComponent.BeamCastComp == null)
		{
			BeamCastComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BeamCastComp), "BeamCastComp"))
		{
			return false;
		}
		if (sceneItemBeamReceiveComponent.CanReceiveBeamActor == null)
		{
			CanReceiveBeamActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CanReceiveBeamActor), "CanReceiveBeamActor"))
		{
			return false;
		}
		return true;
	}
}
