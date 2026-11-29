using Aki.Config;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackAbsoluteTimeStopManager : IQuickHackTimeScaleManager
{
	private int OwnerEntityId;

	private TimerHandle? TimerHandle;

	public void BeginTimeScale(QuickHackDevice config, int ownerEntityId)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		int timeScaleDuration = config.TimeScaleDuration;
		if (timeScaleDuration <= 0)
		{
			return;
		}
		float timeDilation = config.TimeDilation;
		if (!(timeDilation >= 1f))
		{
			OwnerEntityId = ownerEntityId;
			float duration = (float)timeScaleDuration * 0.001f;
			SkillUtils.BeginAbsoluteTimeStop(ownerEntityId, duration, stopMove: true, timeDilation);
			SkillUtils.BeginTimeStopRequest(ownerEntityId, duration);
			TimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				TimerHandle = null;
				EndTimeScaleInternal();
			}), (float)timeScaleDuration, (Stat)null, (string)null, true, 1f);
		}
	}

	public void EndTimeScale()
	{
		TimerHandle? timerHandle = TimerHandle;
		if (timerHandle != null)
		{
			timerHandle.Remove();
		}
		TimerHandle = null;
		EndTimeScaleInternal();
	}

	private void EndTimeScaleInternal()
	{
		if (OwnerEntityId != 0)
		{
			SkillUtils.EndAbsoluteTimeStop(OwnerEntityId);
			SkillUtils.EndTimeStopRequest(OwnerEntityId);
		}
	}
}
