using System;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class PerformPlayMontage : PerformActionBase
{
	private int MontageId;

	private EntityHandle? EntityHandle;

	private Action<UAnimMontage?, bool>? OriginOnBlendOut;

	public PerformPlayMontage()
		: base(EPerformAction.PlayMontage)
	{
	}

	protected override void OnExecute()
	{
		BaseAnimationComponent component = ((EntityComponent)PerformComp).Entity.GetComponent<BaseAnimationComponent>();
		if (component == null)
		{
			FinishExecute();
			return;
		}
		IPlayMontageParam playMontageParam = Param as IPlayMontageParam;
		if (playMontageParam.EndActionOnBlendOut == true)
		{
			OriginOnBlendOut = playMontageParam.OnBlendOutCallback;
			playMontageParam.OnBlendOutCallback = OnBlendOutForFinish;
		}
		MontageId = component.GetMontageManager(Group).PlayMontage(playMontageParam);
		if (MontageId > 0)
		{
			EntityHandle = CreatureModel.Instance.GetEntityById(((ObjectBase)((EntityComponent)PerformComp).Entity).Id);
			if (EntityHandle != null)
			{
				EventSystem.Instance.AddWithTarget((object)EntityHandle, EEventName.PerformMontageStop, (Delegate)new Action<int>(OnMontageStop));
			}
		}
		else
		{
			FinishExecute();
		}
	}

	private void OnBlendOutForFinish(UAnimMontage? montage, bool bInterrupted)
	{
		OriginOnBlendOut?.Invoke(montage, bInterrupted);
		BasePerformComponent? performComp = PerformComp;
		((performComp != null) ? ((EntityComponent)performComp).Entity.GetComponent<BaseAnimationComponent>() : null)?.GetMontageManager(Group).DetachWithoutStop(bInterrupted);
	}

	private void OnMontageStop(int id)
	{
		if (EntityHandle != null && EventSystem.Instance.HasWithTarget((object)EntityHandle, EEventName.PerformMontageStop, (Delegate)new Action<int>(OnMontageStop)))
		{
			EventSystem.Instance.RemoveWithTarget((object)EntityHandle, EEventName.PerformMontageStop, (Delegate)new Action<int>(OnMontageStop));
		}
		if (MontageId == id)
		{
			FinishExecute();
		}
	}

	protected override void OnInterrupt()
	{
		float remainDuration = ((EntityComponent)PerformComp).Entity.GetComponent<BaseAnimationComponent>().GetMontageManager(Group).GetRemainDuration(MontageId);
		((IPlayMontageParam)Param).Duration = remainDuration;
		MontageId = 0;
		if (EventSystem.Instance.HasWithTarget((object)EntityHandle, EEventName.PerformMontageStop, (Delegate)new Action<int>(OnMontageStop)))
		{
			EventSystem.Instance.RemoveWithTarget((object)EntityHandle, EEventName.PerformMontageStop, (Delegate)new Action<int>(OnMontageStop));
		}
	}

	protected override void OnReset()
	{
		if (EntityHandle != null && EventSystem.Instance.HasWithTarget((object)EntityHandle, EEventName.PerformMontageStop, (Delegate)new Action<int>(OnMontageStop)))
		{
			EventSystem.Instance.RemoveWithTarget((object)EntityHandle, EEventName.PerformMontageStop, (Delegate)new Action<int>(OnMontageStop));
		}
		MontageId = 0;
		EntityHandle = null;
		OriginOnBlendOut = null;
	}
}
