using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine;

public class EndlessAudioStateInfo
{
	public float Duration;

	public IDollGrabStageAudioState? AudioState;

	public TimerHandle? AudioTimerHandle;

	public EndlessAudioStateInfo(float duration, IDollGrabStageAudioState audioState)
	{
		Duration = duration;
		AudioState = audioState;
	}

	public void StartAudio()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		if (Duration != 0f)
		{
			AudioTimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				AudioSystem.Instance.SetState(AudioState.Group, AudioState.State, true);
				AudioTimerHandle = null;
			}), Duration * 1000f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			AudioSystem.Instance.SetState(AudioState.Group, AudioState.State, true);
		}
	}

	public void StopAudio()
	{
		if (AudioTimerHandle != null)
		{
			TimerSystem.Instance.Remove(AudioTimerHandle);
			AudioTimerHandle = null;
		}
	}

	public void PauseAudio()
	{
		if (AudioTimerHandle != null)
		{
			TimerSystem.Instance.Pause(AudioTimerHandle, (string)null);
		}
	}

	public void ResumeAudio()
	{
		if (AudioTimerHandle != null)
		{
			TimerSystem.Instance.Resume(AudioTimerHandle);
		}
	}
}
