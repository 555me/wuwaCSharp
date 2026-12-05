using System;
using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskTrackNewSoundArea : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		string s = (string)data[0];
		EUiTabViewName newSoundAreaView = EUiTabViewName.NewSoundAreaView;
		if (UiManager.Instance.IsViewShow(EUiViewName.AdventureGuideView) && AdventureGuideModel.Instance.CurrentGuideTabName == newSoundAreaView)
		{
			GenericPromptController.Instance.ShowPromptByCode("IsInView");
			Finish();
			return;
		}
		if (newSoundAreaView == EUiTabViewName.NewSoundAreaView && !AdventureGuideModel.Instance.CheckTargetDungeonTypeCanShow(EDungeonType.NoSoundArea))
		{
			GenericPromptController.Instance.ShowPromptByCode("NotOpen");
			return;
		}
		AdventureGuideViewOpenData adventureGuideViewOpenData = new AdventureGuideViewOpenData();
		adventureGuideViewOpenData.OpenTabViewName = newSoundAreaView;
		int num = int.Parse(s);
		Nullable silentAreaDetectionConfById = AdventureGuideConfig.Instance.GetSilentAreaDetectionConfById(num);
		if (silentAreaDetectionConfById.HasValue)
		{
			SilentAreaDetection value = silentAreaDetectionConfById.Value;
			adventureGuideViewOpenData.OpenParam = value.Secondary;
			adventureGuideViewOpenData.NewSoundDetectTracingIdList = new int[1] { num };
			AdventureGuideController.Instance.OpenGuideViewWithOpenData(adventureGuideViewOpenData, (bool success, int viewId) =>
			{
				Finish();
			});
			if (UiManager.Instance.IsViewShow(EUiViewName.AdventureGuideView))
			{
				Finish();
			}
		}
	}
}
