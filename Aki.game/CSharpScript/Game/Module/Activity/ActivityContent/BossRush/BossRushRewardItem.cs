using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.BossRush;

internal class BossRushRewardItem : GridProxyAbstract<RewardContentData>
{
	public class EBossRushRewardItemComponent
	{
		public const int NameText = 0;

		public const int NumText = 1;

		public const int RewardLayout = 2;

		public const int RewardItem = 3;

		public const int Button = 4;

		public const int DoingItem = 5;

		public const int ClaimedItem = 6;
	}

	private RewardContentData RewardData;

	private GenericLayout<CommonItemSmallItemGrid, TItem> ItemLayout;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		ItemLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(2), InitGridItem);
	}

	private CommonItemSmallItemGrid InitGridItem()
	{
		return new CommonItemSmallItemGrid();
	}

	public override void Refresh(RewardContentData contentData, bool isSelected, int gridIndex)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		RewardData = contentData;
		IActivityRewardData rewardData = contentData.RewardData;
		if (rewardData.NameTextArgs != null)
		{
			GetText(1).SetText(rewardData.NameTextArgs[0] + "/" + rewardData.NameTextArgs[1], true);
			GetText(0).SetText(rewardData.NameText ?? "", true);
		}
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(rewardData.RewardState == EActivityRewardState.Enable);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(rewardData.RewardState == EActivityRewardState.Disabled);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(rewardData.RewardState == EActivityRewardState.Claimed);
		}
		ItemLayout?.RefreshByData(new List<TItem>(rewardData.RewardList));
	}

	private void OnClickButton()
	{
		RewardData?.RewardData?.ClickFunction?.Invoke();
	}
}
