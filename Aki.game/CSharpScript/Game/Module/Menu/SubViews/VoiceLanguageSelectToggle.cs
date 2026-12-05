using CSharpScript.Launcher.Update;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class VoiceLanguageSelectToggle : LanguageToggleBase
{
	public LanguageUpdater? Updater;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
	}

	protected override void OnStart()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		base.OnStart();
		string audioCodeById = GameSettingsManager.Instance.GetAudioCodeById(Index);
		Updater = LanguageUpdateManager.Instance.GetUpdater(audioCodeById);
		UUIText text = GetText(2);
		((UUIItem)text).SetUIActive(true);
		if (PreToggled)
		{
			LguiUtil.Instance.SetLocalText(text, "InUse");
		}
		else if ((int)Updater.Status != 2)
		{
			LguiUtil.Instance.SetLocalText(text, "NotDownloaded");
		}
		else
		{
			text.SetText("", true);
		}
	}
}
