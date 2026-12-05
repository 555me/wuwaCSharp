using CSharpScript.Game.Common.Event;

public class PerformSwitchState : PerformActionBase
{
	private const int SWITCH_STATE_MAX_TIME = 30000;

	private const int FORCE_DELAY_UPDATE_TIME = 100;

	private Entity? Entity;

	private TimerHandle? WatchDog;

	private TimerHandle? BlendAnimTimer;

	private TimerHandle? ForceDelayTimer;

	public override bool IsAtomic { get; } = true;

	public PerformSwitchState()
		: base(EPerformAction.SwitchState)
	{
	}

	protected override void OnExecute()
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected Obj, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		if (((EntityComponent)PerformComp).Entity.GetComponent<BaseCharacterComponent>() == null)
		{
			FinishExecute();
			return;
		}
		NpcPerformComponent component = ((EntityComponent)PerformComp).Entity.GetComponent<NpcPerformComponent>();
		if (component == null || !component.CanSwitchAnimState(((ISwitchState)Param).TargetStateName))
		{
			FinishExecute();
			return;
		}
		Entity = ((EntityComponent)PerformComp).Entity;
		BaseAnimationComponent component2 = ((EntityComponent)PerformComp).Entity.GetComponent<BaseAnimationComponent>();
		if (component2.GetMontageManager(Group).IsMontagePlaying())
		{
			component2.GetMontageManager(Group).StopMontage(new IStopMontageParam
			{
				Method = EStopMethod.BlendOut,
				BlendOutTime = 0.5f
			});
			BlendAnimTimer = TimerSystem.Instance.Delay((TTimerAction)HandleSwitchStateFromMontage, 250f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			HandleSwitchState();
		}
		EventSystem.Instance.AddWithTarget(Entity, EEventName.NpcAnimStateSwitchEnd, OnSwitchStateEnd);
		WatchDog = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			OnSwitchStateEnd();
		}), 30000f, (Stat)null, (string)null, true, 1f);
	}

	private void HandleSwitchStateFromMontage(float delta)
	{
		BlendAnimTimer = null;
		((EntityComponent)PerformComp).Entity.GetComponent<NpcPerformComponent>()?.SwitchAnimState((ISwitchState)Param);
	}

	private void HandleSwitchState()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		BasePerformComponent? performComp = PerformComp;
		NpcMoveComponent obj = ((performComp != null) ? ((EntityComponent)performComp).Entity.GetComponent<NpcMoveComponent>() : null);
		if (obj != null && obj.IsTurning)
		{
			EventSystem.Instance.AddWithTarget(Entity, EEventName.CharTurnEnd, OnCharTurnEnd);
			return;
		}
		ForceDelayTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			ForceDelayTimer = null;
			BasePerformComponent? performComp2 = PerformComp;
			((performComp2 != null) ? ((EntityComponent)performComp2).Entity.GetComponent<NpcPerformComponent>() : null)?.SwitchAnimState((ISwitchState)Param);
		}), 100f, (Stat)null, (string)null, true, 1f);
	}

	private void OnCharTurnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(Entity, EEventName.CharTurnEnd, OnCharTurnEnd);
		HandleSwitchState();
	}

	private void OnSwitchStateEnd()
	{
		Entity? entity = Entity;
		if (entity != null && ((ObjectBase)entity).Valid)
		{
			if (EventSystem.Instance.HasWithTarget(Entity, EEventName.NpcAnimStateSwitchEnd, OnSwitchStateEnd))
			{
				EventSystem.Instance.RemoveWithTarget(Entity, EEventName.NpcAnimStateSwitchEnd, OnSwitchStateEnd);
			}
			if (EventSystem.Instance.HasWithTarget(Entity, EEventName.CharTurnEnd, OnCharTurnEnd))
			{
				EventSystem.Instance.RemoveWithTarget(Entity, EEventName.CharTurnEnd, OnCharTurnEnd);
			}
			TimerHandle? watchDog = WatchDog;
			if (watchDog != null)
			{
				watchDog.Remove();
			}
			WatchDog = null;
			Entity = null;
			FinishExecute();
		}
	}

	protected override void OnReset()
	{
		if (Entity != null)
		{
			if (EventSystem.Instance.HasWithTarget(Entity, EEventName.NpcAnimStateSwitchEnd, OnSwitchStateEnd))
			{
				EventSystem.Instance.RemoveWithTarget(Entity, EEventName.NpcAnimStateSwitchEnd, OnSwitchStateEnd);
			}
			if (EventSystem.Instance.HasWithTarget(Entity, EEventName.CharTurnEnd, OnCharTurnEnd))
			{
				EventSystem.Instance.RemoveWithTarget(Entity, EEventName.CharTurnEnd, OnCharTurnEnd);
			}
		}
		TimerHandle? watchDog = WatchDog;
		if (watchDog != null)
		{
			watchDog.Remove();
		}
		WatchDog = null;
		Entity = null;
		TimerHandle? blendAnimTimer = BlendAnimTimer;
		if (blendAnimTimer != null)
		{
			blendAnimTimer.Remove();
		}
		BlendAnimTimer = null;
		TimerHandle? forceDelayTimer = ForceDelayTimer;
		if (forceDelayTimer != null)
		{
			forceDelayTimer.Remove();
		}
		ForceDelayTimer = null;
	}
}
