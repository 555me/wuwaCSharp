using System;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Npc.Logics;

public class PlayingMontageInfo
{
	public int Uid;

	public int EntityId;

	public string MontagePath = "";

	public PlayMontageConfig? MontageConfig;

	public CharacterAnimationComponent? AnimComp;

	public UAnimMontage? BodyMontage;

	public TimerHandle? TimerHandle;

	private Func<PlayingMontageInfo?, bool>? OnCheckPlayCondition;

	private Action<PlayingMontageInfo?>? OnPlayMontage;

	private Action<PlayingMontageInfo?>? OnStopMontage;

	public PlayingMontageInfo(CharacterAnimationComponent animComp, int uid, string path, PlayMontageConfig config, Action<PlayingMontageInfo?>? onPlay = null, Action<PlayingMontageInfo?>? onStop = null, Func<PlayingMontageInfo?, bool>? onCheck = null)
	{
		EntityId = ((ObjectBase)((EntityComponent)animComp).Entity).Id;
		AnimComp = animComp;
		Uid = uid;
		MontagePath = path;
		MontageConfig = config;
		OnPlayMontage = onPlay;
		OnStopMontage = onStop;
		OnCheckPlayCondition = onCheck;
	}

	public bool CheckPlayCondition()
	{
		if (OnCheckPlayCondition != null)
		{
			return OnCheckPlayCondition(this);
		}
		return true;
	}

	public void OnClearInfo()
	{
		if (OnStopMontage != null)
		{
			OnStopMontage(this);
		}
		if (TimerHandle != null && TimerSystem.Instance.Has(TimerHandle))
		{
			TimerSystem.Instance.Remove(TimerHandle);
			TimerHandle = null;
		}
		MontageConfig = null;
		OnPlayMontage = null;
		OnStopMontage = null;
		OnCheckPlayCondition = null;
	}

	public void PlayMontageLoop(Action<BaseAnimationComponent, PlayingMontageInfo, bool?, Action<UAnimMontage?, bool>?> endCallback)
	{
		if (OnPlayMontage != null)
		{
			OnPlayMontage(this);
		}
		PlayMontageLogic(endCallback);
	}

	private void PlayMontageLogic(Action<BaseAnimationComponent, PlayingMontageInfo, bool?, Action<UAnimMontage?, bool>?> endCallback)
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected Obj, but got Unknown
		CharacterAnimationComponent? animComp = AnimComp;
		if (animComp == null || !((EntityComponent)animComp).Valid)
		{
			return;
		}
		if (MontageConfig.IsInfiniteLoop && MontageConfig.IsPlayLoop)
		{
			PlayMontageUtils.Instance.Play(AnimComp, BodyMontage);
			return;
		}
		double num = 0.0;
		if (MontageConfig.IsPlayLoop)
		{
			num = MontageConfig.PlayMontageTime;
			PlayMontageUtils.Instance.Play(AnimComp, BodyMontage);
		}
		else
		{
			num = MontageConfig.OncePlayTime;
			PlayMontageUtils.Instance.PlayOnce(AnimComp, BodyMontage);
		}
		MontageConfig.PlayMontageTime -= num;
		if (!MontageConfig.IsInfiniteLoop && MontageConfig.PlayMontageTime <= 20.0)
		{
			TimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				TimerHandle = null;
				CharacterAnimationComponent? animComp2 = AnimComp;
				if (animComp2 != null && ((EntityComponent)animComp2).Valid)
				{
					endCallback(AnimComp, this, null, null);
				}
			}), (float)(int)num, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			TimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				TimerHandle = null;
				PlayMontageLoop(endCallback);
			}), (float)(int)num, (Stat)null, (string)null, true, 1f);
		}
	}
}
