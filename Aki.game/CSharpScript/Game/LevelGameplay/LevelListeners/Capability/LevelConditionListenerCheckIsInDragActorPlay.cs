using System;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay.LevelListeners.Capability;

public class LevelConditionListenerCheckIsInDragActorPlay : LevelListenerBase
{
	private void OnDragActorPlayActivationChanged(bool active)
	{
		Callback?.Invoke(null);
	}

	protected override void OnListen(object listeningInfo, TListenerCallbackFunc callback, GeneralContext? context = null, params object[] otherParams)
	{
		EventSystem.Instance.Add<bool>(EEventName.DragActorPlayActivationChanged, OnDragActorPlayActivationChanged);
	}

	protected override void OnUnListen()
	{
		EventSystem.Instance.Remove(EEventName.DragActorPlayActivationChanged, (Delegate)new Action<bool>(OnDragActorPlayActivationChanged));
	}
}
