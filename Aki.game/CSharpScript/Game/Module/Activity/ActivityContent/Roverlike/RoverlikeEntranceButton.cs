using System;
using Aki.Config;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeEntranceButton : ButtonItem
{
	private class EEntranceButtonDefine
	{
		public const int RedDotItem = 2;

		public const int PnlSaveInfo = 3;

		public const int TxtSaveInfo = 4;
	}

	public RoverlikeEntranceButton(UUIItem? uiItem = null)
		: base(uiItem)
	{
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((2, typeof(UUIItem)));
		ComponentRegisterInfos.Add((3, typeof(UUIItem)));
		ComponentRegisterInfos.Add((4, typeof(UUIText)));
	}

	public void RefreshSaveInfo(RoverlikeActivityData? activityData)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(3);
		bool flag = activityData?.HasSaveProgress() ?? false;
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			UUIText text = GetText(4);
			RoverRogueHistoryInsInfo historyInsInfo = activityData.HistoryInsInfo;
			Nullable insConfig = RoverlikeConfig.Instance.GetInsConfig(historyInsInfo.CurInsId);
			object obj;
			if (!insConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				RoverRogueIns valueOrDefault = insConfig.GetValueOrDefault();
				obj = valueOrDefault.Name;
			}
			string text2 = (string)obj;
			string text3 = ((!string.IsNullOrEmpty(text2)) ? (ConfigMultiTextLang.GetLocalTextNew(text2, (string)null) ?? "") : "");
			string text4 = $"{historyInsInfo.CurLayer}/{historyInsInfo.TotalLayer}";
			LguiUtil.Instance.SetLocalTextNew(text, "RoverRogue_GameProcessShow", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { text3, text4 }));
		}
	}

	public void RefreshNewLevelUnlockRedDot(RoverlikeActivityData? activityData)
	{
		bool uIActive = activityData?.HasNewLevelUnlockRedDot() ?? false;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}
}
