using System;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class LanguageDownloadTips : ResourceUpdateViewBase
{
	private readonly LanguageUpdater? Updater;

	private readonly string LanguageText = "";

	public LanguageDownloadTips(LanguageUpdater updater, string languageTest)
	{
		Updater = updater;
		LanguageText = languageTest;
	}

	public override void UpdatePatchProgress(long receiveSize, long curProgress, long totalProgress, long downloadSpeed)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		if (Updater == null)
		{
			Log.Instance.Error((ELogModule)5, (ELogAuthor)65, "UpdatePatchProgress时，找不到对应的LanguageUpdater", default(ReadOnlySpan<(string, object)>));
		}
		else if (curProgress == totalProgress)
		{
			Updater.CalculateDownloadStatus("LanguageDownloadTips UpdatePatchProgress");
			if ((int)Updater.Status == 2)
			{
				ScrollingTipsController.Instance.ShowTipsById("LanguageDownloadFinished", LanguageText);
			}
		}
	}
}
