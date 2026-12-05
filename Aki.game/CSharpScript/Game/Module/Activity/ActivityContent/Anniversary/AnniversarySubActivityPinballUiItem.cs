using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Anniversary;

public class AnniversarySubActivityPinballUiItem : AnniversaryActivityEnterItem
{
	public override void ChildUpdateTips()
	{
		UUIText text = GetText(1);
		if (text == null || Data == null)
		{
			return;
		}
		((UUIItem)text).SetUIActive(false);
		if (!(Data is AnniversarySubActivityPinball { ActivityData: not null } anniversarySubActivityPinball) || !anniversarySubActivityPinball.ActivityData.IsUnLock())
		{
			return;
		}
		if (anniversarySubActivityPinball.GetNewChapter())
		{
			((UUIItem)text).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(text, "Activity_Anniversary2_01_New");
			return;
		}
		long nextLockedChapterTime = anniversarySubActivityPinball.GetNextLockedChapterTime();
		if (nextLockedChapterTime > 0)
		{
			string text2 = TextConfig.Instance.GetMultiTextByKey("Activity_Anniversary2_01_Time") ?? "";
			string remainTimeText = ActivityModel.Instance.GetRemainTimeText(nextLockedChapterTime, text2);
			if (!string.IsNullOrEmpty(remainTimeText))
			{
				((UUIItem)text).SetUIActive(true);
				text.SetText(remainTimeText, true);
			}
		}
	}
}
