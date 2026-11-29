using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay.LevelListeners;

public class LevelConditionListenerCheckIsInDartGameplay : LevelListenerBase
{
	private void OnDartsGameplayActiveChanged(bool active)
	{
		Callback?.Invoke(null);
	}

	protected override void OnListen(object listeningInfo, TListenerCallbackFunc callback, GeneralContext? context = null, params object[] otherParams)
	{
		EventSystem.Instance.Add<bool>(EEventName.DartsGameplayActiveChanged, OnDartsGameplayActiveChanged);
	}

	protected override void OnUnListen()
	{
		EventSystem.Instance.Remove<bool>(EEventName.DartsGameplayActiveChanged, OnDartsGameplayActiveChanged);
	}
}
