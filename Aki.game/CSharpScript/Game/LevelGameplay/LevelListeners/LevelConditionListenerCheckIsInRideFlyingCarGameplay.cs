using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay.LevelListeners;

public class LevelConditionListenerCheckIsInRideFlyingCarGameplay : LevelListenerBase
{
	private void OnGameplayActiveChanged(bool active)
	{
		Callback?.Invoke(null);
	}

	protected override void OnListen(object listeningInfo, TListenerCallbackFunc callback, GeneralContext? context = null, params object[] otherParams)
	{
		EventSystem.Instance.Add<bool>(EEventName.RideFlyingCarGameplayActiveChanged, OnGameplayActiveChanged);
	}

	protected override void OnUnListen()
	{
		EventSystem.Instance.Remove<bool>(EEventName.RideFlyingCarGameplayActiveChanged, OnGameplayActiveChanged);
	}
}
