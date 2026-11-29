using System;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Common.GameplayAction.ActionImplement;

public class NpcPlayMontageAction : GameplayAction
{
	private EntityHandle? EntityHandle;

	private UAnimMontage? Montage;

	private bool NeedInterrupt = true;

	public void Init(EntityHandle entityHandle, UAnimMontage montage, bool isLoop, bool needInterrupt = true)
	{
		IsLoopInner = isLoop;
		EntityHandle = entityHandle;
		Montage = montage;
		NeedInterrupt = needInterrupt;
	}

	protected override void OnExecuteAction()
	{
		UAnimMontage montage = Montage;
		if (montage == null || !((UnrealObject)montage).IsValid())
		{
			FinishExecute();
			return;
		}
		EntityHandle entityHandle = EntityHandle;
		if (entityHandle == null || !entityHandle.IsInit)
		{
			FinishExecute();
			return;
		}
		BasePerformComponent component = ((Entity)entityHandle.Entity).GetComponent<BasePerformComponent>();
		if (component == null)
		{
			FinishExecute();
			return;
		}
		bool isLoopInner = IsLoopInner;
		component.PlayPerformMontage(EPerformMode.Action, new IPlayMontageParam
		{
			MontageAsset = montage,
			IsLoop = isLoopInner
		}, null, isLoopInner ? null : ((Action<int>)((int _) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected Obj, but got Unknown
			TimerSystem.Instance.Next((TTimerAction)((float num) =>
			{
				FinishExecute();
			}), (Stat)null, (string)null);
		})));
	}

	protected override void OnInterruptAction()
	{
		if (!NeedInterrupt)
		{
			return;
		}
		UAnimMontage montage = Montage;
		if (montage != null && ((UnrealObject)montage).IsValid())
		{
			EntityHandle entityHandle = EntityHandle;
			if (entityHandle != null && entityHandle.IsInit)
			{
				((Entity)entityHandle.Entity).GetComponent<BasePerformComponent>()?.StopPerformMontage(EPerformMode.Action, new IStopMontageParam
				{
					Method = EStopMethod.BlendOut,
					Montage = montage,
					BlendOutTime = 0.1f
				});
			}
		}
	}
}
