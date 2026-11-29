using System;
using CSharpScript.Game.Common.Event;

public class PerformStartMove : PerformActionBase
{
	private const int MONTAGE_MAX_STOP_TIME = 10000;

	private const int IMPACTED_MAX_STOP_TIME = 20000;

	private int SplineId;

	private string Context = "";

	private EntityHandle? EntityHandle;

	private WorldEntity? CachedEntity;

	private TimerHandle? DelayTimer;

	public PerformStartMove()
		: base(EPerformAction.StartMove)
	{
	}

	protected override void OnExecute()
	{
		if (((EntityComponent)PerformComp).Entity.GetComponent<BaseCharacterComponent>() == null)
		{
			FinishExecute();
			return;
		}
		SplineId = ((IStartMoveParams)Param).SplineId;
		Context = ((IStartMoveParams)Param).Context ?? "";
		EntityHandle = CreatureModel.Instance.GetEntityById(((ObjectBase)((EntityComponent)PerformComp).Entity).Id);
		CachedEntity = EntityHandle?.Entity;
		ExecuteMoveTask();
	}

	private void ExecuteMoveTask()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		CommonNpcPerformComponent component = ((EntityComponent)PerformComp).Entity.GetComponent<CommonNpcPerformComponent>();
		BaseAnimationComponent component2 = ((EntityComponent)PerformComp).Entity.GetComponent<BaseAnimationComponent>();
		if (component2 != null && component2.GetMontageManager(Group).IsMontagePlaying())
		{
			component2.GetMontageManager(Group).StopMontage(new IStopMontageParam
			{
				Method = EStopMethod.WaitLoopToEnd
			});
			DelayTimer = TimerSystem.Instance.Delay((TTimerAction)GuaranteeMoveTo, 10000f, (Stat)null, (string)null, true, 1f);
			EventSystem.Instance.AddWithTarget((object)EntityHandle, EEventName.PerformMontageStop, (Delegate)new Action<int>(OnMontageEnded));
		}
		else if (component != null && component.IsBeingAttacked)
		{
			DelayTimer = TimerSystem.Instance.Delay((TTimerAction)GuaranteeMoveTo, 20000f, (Stat)null, (string)null, true, 1f);
			EventSystem.Instance.AddWithTarget(EntityHandle, EEventName.OnNpcBeenAttackedEnd, HandleMoveTo);
		}
		else if (component != null && component.IsBeingImpacted)
		{
			DelayTimer = TimerSystem.Instance.Delay((TTimerAction)GuaranteeMoveTo, 20000f, (Stat)null, (string)null, true, 1f);
			EventSystem.Instance.AddWithTarget(EntityHandle, EEventName.OnNpcBeenImpactedEnd, HandleMoveTo);
		}
		else
		{
			HandleMoveTo();
		}
	}

	private void GuaranteeMoveTo(float delta)
	{
		HandleMoveTo();
	}

	private void OnMontageEnded(int handleId)
	{
		HandleMoveTo();
	}

	private void HandleMoveTo()
	{
		RemovePreExecuteEvents();
		TimerHandle? delayTimer = DelayTimer;
		if (delayTimer != null)
		{
			delayTimer.Remove();
		}
		DelayTimer = null;
		EntityHandle? entityHandle = EntityHandle;
		if (entityHandle == null || !entityHandle.Valid)
		{
			FinishExecute();
			return;
		}
		CharacterPatrolComponent component = ((EntityComponent)PerformComp).Entity.GetComponent<CharacterPatrolComponent>();
		if (component.HasPatrolRecord(SplineId))
		{
			component.ResumePatrol(SplineId, "PerformStartMove:OnReset");
			component.ResumePatrol(SplineId, Context);
		}
		else
		{
			component.StartPatrol(SplineId, (IStartMoveParams)Param);
		}
		EventSystem.Instance.AddWithTarget((object)CachedEntity, EEventName.OnPatrolStop, (Delegate)new Action<int>(OnMoveStop));
		EventSystem.Instance.AddWithTarget(EntityHandle, EEventName.OnNpcBeenAttackedStart, OnMovePause);
		EventSystem.Instance.AddWithTarget(EntityHandle, EEventName.OnNpcBeenImpactedStart, OnMovePause);
		EventSystem.Instance.AddWithTarget(EntityHandle, EEventName.OnNpcBeenAttackedEnd, OnMoveResume);
		EventSystem.Instance.AddWithTarget(EntityHandle, EEventName.OnNpcBeenImpactedEnd, OnMoveResume);
	}

	private void OnMovePause()
	{
		((EntityComponent)PerformComp).Entity.GetComponent<CharacterPatrolComponent>().PausePatrol(SplineId, "PerformStartMove");
	}

	private void OnMoveResume()
	{
		((EntityComponent)PerformComp).Entity.GetComponent<CharacterPatrolComponent>().ResumePatrol(SplineId, "PerformStartMove");
	}

	private void OnMoveStop(int splineId)
	{
		if (splineId == SplineId)
		{
			ClearState();
			FinishExecute();
		}
	}

	private void RemoveEvents()
	{
		if (EntityHandle != null)
		{
			if (CachedEntity != null && EventSystem.Instance.HasWithTarget((object)CachedEntity, EEventName.OnPatrolStop, (Delegate)new Action<int>(OnMoveStop)))
			{
				EventSystem.Instance.RemoveWithTarget((object)CachedEntity, EEventName.OnPatrolStop, (Delegate)new Action<int>(OnMoveStop));
			}
			if (EventSystem.Instance.HasWithTarget(EntityHandle, EEventName.OnNpcBeenAttackedStart, OnMovePause))
			{
				EventSystem.Instance.RemoveWithTarget(EntityHandle, EEventName.OnNpcBeenAttackedStart, OnMovePause);
			}
			if (EventSystem.Instance.HasWithTarget(EntityHandle, EEventName.OnNpcBeenImpactedStart, OnMovePause))
			{
				EventSystem.Instance.RemoveWithTarget(EntityHandle, EEventName.OnNpcBeenImpactedStart, OnMovePause);
			}
			if (EventSystem.Instance.HasWithTarget(EntityHandle, EEventName.OnNpcBeenAttackedEnd, OnMoveResume))
			{
				EventSystem.Instance.RemoveWithTarget(EntityHandle, EEventName.OnNpcBeenAttackedEnd, OnMoveResume);
			}
			if (EventSystem.Instance.HasWithTarget(EntityHandle, EEventName.OnNpcBeenImpactedEnd, OnMoveResume))
			{
				EventSystem.Instance.RemoveWithTarget(EntityHandle, EEventName.OnNpcBeenImpactedEnd, OnMoveResume);
			}
			RemovePreExecuteEvents();
		}
	}

	private void RemovePreExecuteEvents()
	{
		if (EntityHandle != null)
		{
			if (EventSystem.Instance.HasWithTarget((object)EntityHandle, EEventName.PerformMontageStop, (Delegate)new Action<int>(OnMontageEnded)))
			{
				EventSystem.Instance.RemoveWithTarget((object)EntityHandle, EEventName.PerformMontageStop, (Delegate)new Action<int>(OnMontageEnded));
			}
			if (EventSystem.Instance.HasWithTarget(EntityHandle, EEventName.OnNpcBeenAttackedEnd, HandleMoveTo))
			{
				EventSystem.Instance.RemoveWithTarget(EntityHandle, EEventName.OnNpcBeenAttackedEnd, HandleMoveTo);
			}
			if (EventSystem.Instance.HasWithTarget(EntityHandle, EEventName.OnNpcBeenImpactedEnd, HandleMoveTo))
			{
				EventSystem.Instance.RemoveWithTarget(EntityHandle, EEventName.OnNpcBeenImpactedEnd, HandleMoveTo);
			}
		}
	}

	protected void ClearState()
	{
		RemoveEvents();
		SplineId = 0;
		Context = "";
		EntityHandle = null;
		CachedEntity = null;
		TimerHandle? delayTimer = DelayTimer;
		if (delayTimer != null)
		{
			delayTimer.Remove();
		}
		DelayTimer = null;
	}

	protected override void OnInterrupt()
	{
		int splineId = SplineId;
		EntityHandle? entityHandle = EntityHandle;
		object obj;
		if (entityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterPatrolComponent>() : null);
		}
		((CharacterPatrolComponent)obj)?.PausePatrol(splineId, "PerformStartMove:OnReset");
		RemoveEvents();
		TimerHandle? delayTimer = DelayTimer;
		if (delayTimer != null)
		{
			delayTimer.Remove();
		}
		DelayTimer = null;
	}

	protected override void OnRestore()
	{
		ExecuteMoveTask();
	}

	protected override void OnReset()
	{
		int splineId = SplineId;
		EntityHandle? entityHandle = EntityHandle;
		object obj;
		if (entityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterPatrolComponent>() : null);
		}
		ClearState();
		((CharacterPatrolComponent)obj)?.PausePatrol(splineId, "PerformStartMove:OnReset");
	}
}
