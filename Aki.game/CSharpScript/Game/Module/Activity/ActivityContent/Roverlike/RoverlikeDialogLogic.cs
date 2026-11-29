using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeDialogLogic
{
	private int PlayEventResult;

	private Action? FinishCallback;

	private int PlayVersion;

	public void PlayAudio(string eventPath, Action? finishCallback = null)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		Stop();
		string text = AudioSystem.Instance.parseAudioEventPath(eventPath);
		if (text == null)
		{
			finishCallback?.Invoke();
			return;
		}
		int currentVersion = ++PlayVersion;
		FinishCallback = finishCallback;
		PlayEventResult = AudioSystem.Instance.PostEvent(text, (Nullable)null, (Nullable)new PostEventArgs
		{
			CallbackMask = (ECallbackMask)1,
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				if ((int)callbackType == 0)
				{
					OnFinish(currentVersion);
				}
			}
		});
	}

	public void Stop()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		PlayVersion++;
		if (PlayEventResult != 0)
		{
			AudioSystem.Instance.ExecuteAction(PlayEventResult, (EAudioActionType)0, (Nullable)new ExecuteActionArgs((int?)0, (Nullable)null, (AActor)null));
			PlayEventResult = 0;
		}
		FinishCallback = null;
	}

	private void OnFinish(int version)
	{
		if (version == PlayVersion)
		{
			PlayEventResult = 0;
			Action? finishCallback = FinishCallback;
			FinishCallback = null;
			finishCallback?.Invoke();
		}
	}
}
