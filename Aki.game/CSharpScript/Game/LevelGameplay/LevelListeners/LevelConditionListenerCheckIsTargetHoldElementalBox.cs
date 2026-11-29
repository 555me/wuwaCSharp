using System;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay.LevelListeners;

public class LevelConditionListenerCheckIsTargetHoldElementalBox : LevelListenerBase
{
	private void OnCoreChanged()
	{
		Callback?.Invoke(null);
	}

	protected override void OnListen(object listeningInfo, TListenerCallbackFunc callback, GeneralContext? context = null, params object[] otherParams)
	{
		if (!EventSystem.Instance.Has(EEventName.OnElementalFoundationCoreChanged, OnCoreChanged))
		{
			EventSystem.Instance.Add(EEventName.OnElementalFoundationCoreChanged, (Action)OnCoreChanged);
		}
	}

	protected override void OnUnListen()
	{
		if (EventSystem.Instance.Has(EEventName.OnElementalFoundationCoreChanged, OnCoreChanged))
		{
			EventSystem.Instance.Remove(EEventName.OnElementalFoundationCoreChanged, (Action)OnCoreChanged);
		}
	}
}
