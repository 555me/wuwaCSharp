using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Npc.Logics;

public class PerformTurn : PerformActionBase
{
	private const int TURN_MAX_TIME = 3000;

	private Entity? Entity;

	private TimerHandle? WatchDog;

	private TimerHandle? BlendAnimTimer;

	public override bool IsAtomic { get; } = true;

	public PerformTurn()
		: base(EPerformAction.Turn)
	{
	}

	protected override void OnExecute()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected Obj, but got Unknown
		if (((EntityComponent)PerformComp).Entity.GetComponent<CharacterActorComponent>() == null)
		{
			FinishExecute();
			return;
		}
		BaseAnimationComponent component = ((EntityComponent)PerformComp).Entity.GetComponent<BaseAnimationComponent>();
		if (component.GetMontageManager(Group).IsMontagePlaying())
		{
			component.GetMontageManager(Group).StopMontage(new IStopMontageParam
			{
				Method = EStopMethod.BlendOut,
				BlendOutTime = 0.5f
			});
			BlendAnimTimer = TimerSystem.Instance.Delay((TTimerAction)HandleTurn, 250f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			HandleTurn(0f);
		}
	}

	private void HandleTurn(float delta)
	{
		BlendAnimTimer = null;
		CharacterActorComponent component = ((EntityComponent)PerformComp).Entity.GetComponent<CharacterActorComponent>();
		ITurnParam turnParam = (ITurnParam)Param;
		if (turnParam.TargetLocation != null)
		{
			if (NpcTurnToLookAtUtils.TurnToTargetOrLookAtForSmallAngle(((EntityComponent)PerformComp).Entity, component, turnParam.TargetLocation, turnParam.TurnSpeed.GetValueOrDefault(), turnParam.ContainZ == true, turnParam.MinTurnTimeSeconds.GetValueOrDefault(), turnParam.UseLookAtForThisTurn == true, turnParam.SightTarget) == ETurnToTargetResult.LookAt)
			{
				FinishExecute();
			}
			else
			{
				StartWaitTurnEnd();
			}
		}
		else if (turnParam.Direction != null)
		{
			AiControllerLibrary.TurnToDirect(component, turnParam.Direction, turnParam.TurnSpeed.GetValueOrDefault(), turnParam.ContainZ == true, turnParam.MinTurnTimeSeconds.GetValueOrDefault());
			StartWaitTurnEnd();
		}
		else
		{
			FinishExecute();
		}
	}

	private void OnTurnEnd()
	{
		Entity? entity = Entity;
		if (entity != null && ((ObjectBase)entity).Valid)
		{
			if (EventSystem.Instance.HasWithTarget(Entity, EEventName.CharTurnEnd, OnTurnEnd))
			{
				EventSystem.Instance.RemoveWithTarget(Entity, EEventName.CharTurnEnd, OnTurnEnd);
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
		if (Entity != null && EventSystem.Instance.HasWithTarget(Entity, EEventName.CharTurnEnd, OnTurnEnd))
		{
			EventSystem.Instance.RemoveWithTarget(Entity, EEventName.CharTurnEnd, OnTurnEnd);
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
	}

	private void StartWaitTurnEnd()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		Entity = ((EntityComponent)PerformComp).Entity;
		EventSystem.Instance.AddWithTarget(Entity, EEventName.CharTurnEnd, OnTurnEnd);
		WatchDog = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			OnTurnEnd();
		}), 3000f, (Stat)null, (string)null, true, 1f);
	}
}
