using System;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay.LevelListeners;

public class LevelConditionListenerCheckFollowShooterActive : LevelListenerBase
{
	private void FollowerEnableChangeEventHandle(bool isEnable)
	{
		Callback?.Invoke(ClientEventContext.Create(EEventName.OnPlayerFollowerEnableChange, isEnable));
	}

	protected override void OnListen(object listeningInfo, TListenerCallbackFunc callback, GeneralContext? context = null, params object[] otherParams)
	{
		if (!EventSystem.Instance.Has(EEventName.OnPlayerFollowerEnableChange, (Delegate)new Action<bool>(FollowerEnableChangeEventHandle)))
		{
			EventSystem.Instance.Add<bool>(EEventName.OnPlayerFollowerEnableChange, FollowerEnableChangeEventHandle);
		}
	}

	protected override void OnUnListen()
	{
		if (new Action<bool>(FollowerEnableChangeEventHandle) != null && EventSystem.Instance.Has(EEventName.OnPlayerFollowerEnableChange, (Delegate)new Action<bool>(FollowerEnableChangeEventHandle)))
		{
			EventSystem.Instance.Remove(EEventName.OnPlayerFollowerEnableChange, (Delegate)new Action<bool>(FollowerEnableChangeEventHandle));
		}
	}
}
