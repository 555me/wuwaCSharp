using System;
using CSharpScript.Game.NewWorld.Character.Npc.Logics;
using UnrealEngine;

public class CustomPlayMontage : CustomActionBase
{
	private readonly BasePerformComponent? PerformComp;

	private readonly CharacterAnimationComponent AnimComp;

	private readonly string Path;

	private readonly IAnimStateParam? State;

	private readonly Action? OnPlayMontage;

	private readonly Action? OnStopMontage;

	private int PlayMontageId = -1;

	public CustomPlayMontage(BasePerformComponent? performComp, CharacterAnimationComponent animComp, string path, IAnimStateParam? state = null, Action? onPlayMontage = null, Action? onStopMontage = null, Action? callback = null)
	{
		PerformComp = performComp;
		AnimComp = animComp;
		Path = path;
		State = state;
		OnPlayMontage = onPlayMontage;
		OnStopMontage = onStopMontage;
		Callback = callback;
	}

	protected override void OnRunAction()
	{
		if (AnimComp == null)
		{
			Finish(success: false);
			return;
		}
		Action playMontage = () =>
		{
			OnPlayMontage?.Invoke();
		};
		Action<UAnimMontage> onPlay = (UAnimMontage? _) =>
		{
			playMontage();
		};
		Action<PlayingMontageInfo> onPlayMontage = (PlayingMontageInfo? _) =>
		{
			playMontage();
		};
		int lastAnimState = (PerformComp as NpcPerformComponent)?.CurAnimState ?? (-1);
		Action stopMontage = () =>
		{
			if (!CheckFinish(0f))
			{
				OnStopMontage?.Invoke();
				Finish(success: true);
				if (PerformComp != null)
				{
					(PerformComp as NpcPerformComponent)?.SwitchAnimState(new SwitchState
					{
						TargetStateName = (PerformComp as NpcPerformComponent).GetAnimStateName(lastAnimState),
						Context = "[CustomAction][CustomPlayMontage]切回之前的状态"
					});
				}
			}
		};
		Action<UAnimMontage, bool> onEnd = (UAnimMontage? _, bool _) =>
		{
			stopMontage();
		};
		Action<PlayingMontageInfo> onStopMontage = (PlayingMontageInfo? _) =>
		{
			stopMontage();
		};
		if (PerformComp != null)
		{
			PlayMontageId = PerformComp.VolatileMontagePlayByLoad(EPerformMode.Action, Path, State, onPlay, onEnd, 0f, 0f, false, false, false);
		}
		else
		{
			PlayMontageId = PlayMontageUtils.Instance.LoadAndPlayMontage(AnimComp, Path, new PlayMontageConfig(), onPlayMontage, onStopMontage);
		}
		if (PlayMontageId < 0)
		{
			Finish(success: false);
		}
	}

	protected override void OnAbort()
	{
		if (PlayMontageId >= 0)
		{
			if (PerformComp != null)
			{
				PerformComp.VolatileMontageStopByLoad(EPerformMode.Ecology, PlayMontageId, EStopMethod.BlendOut);
			}
			else
			{
				PlayMontageUtils.Instance.ClearAndStopMontage(PlayMontageId, AnimComp);
			}
		}
	}
}
