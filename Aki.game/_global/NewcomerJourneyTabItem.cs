using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class NewcomerJourneyTabItem : GridProxyAbstract<AdventureTaskChapterV2>
{
	private class EComponents
	{
		public const int ClickToggle = 0;

		public const int ShowText = 1;

		public const int StateIcon = 2;

		public const int RedDotItem = 3;

		public const int SelectBg = 4;
	}

	private const string NEWCOMER_TAB_LOCKED_RESOURCE_ID = "SP_TabLock";

	private const string NEWCOMER_TAB_FINISH_RESOURCE_ID = "SP_TabFinish";

	protected Nullable Config;

	protected ActivityNewcomerJourneyData? ActivityData;

	private Action<AdventureTaskChapterV2, int>? BtnClickCb;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickButton));
		BtnBindInfo = list2;
	}

	public void SetActivityData(ActivityNewcomerJourneyData data)
	{
		ActivityData = data;
	}

	public override void Refresh(AdventureTaskChapterV2 config, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		GridIndex = gridIndex;
		if (ActivityData == null)
		{
			return;
		}
		bool chapterHasReward = ActivityData.GetChapterHasReward(config.Id);
		GetItem(3).SetUIActive(chapterHasReward);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), config.Name);
		EToggleState val = (EToggleState)(isSelected ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, false, false, false);
		}
		bool chapterIsLock = ActivityData.GetChapterIsLock(config.Id);
		bool chapterTaskAllComplete = ActivityData.GetChapterTaskAllComplete(config.Id);
		bool chapterRewardHasGet = ActivityData.GetChapterRewardHasGet(config.Id);
		UUISprite sprite = GetSprite(2);
		((UUIItem)sprite).SetUIActive(chapterIsLock | chapterTaskAllComplete);
		if (chapterIsLock || (chapterTaskAllComplete & chapterRewardHasGet))
		{
			string resourceId = (chapterIsLock ? "SP_TabLock" : "SP_TabFinish");
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
			if (!string.IsNullOrEmpty(resourcePath))
			{
				TrySetSpriteByPath(resourcePath, sprite, setSize: false);
			}
		}
	}

	public void SetBtnClickCallback(Action<AdventureTaskChapterV2, int> callback)
	{
		BtnClickCb = callback;
	}

	private void OnClickButton(EToggleState state)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		BtnClickCb?.Invoke(Config.Value, GridIndex);
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}
}
