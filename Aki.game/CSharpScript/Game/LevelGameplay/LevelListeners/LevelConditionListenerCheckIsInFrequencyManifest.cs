using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay.LevelListeners;

public class LevelConditionListenerCheckIsInFrequencyManifest : LevelListenerBase
{
	private void OnConsciousnessManifestActiveChanged(bool active)
	{
		Callback?.Invoke(null);
	}

	protected override void OnListen(object listeningInfo, TListenerCallbackFunc callback, GeneralContext? context = null, params object[] otherParams)
	{
		EventSystem.Instance.Add<bool>(EEventName.ConsciousnessManifestActiveChanged, OnConsciousnessManifestActiveChanged);
	}

	protected override void OnUnListen()
	{
		EventSystem.Instance.Remove<bool>(EEventName.ConsciousnessManifestActiveChanged, OnConsciousnessManifestActiveChanged);
	}
}
