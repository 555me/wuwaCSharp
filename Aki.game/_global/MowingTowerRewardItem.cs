using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class MowingTowerRewardItem : GridProxyAbstract<IActivityRewardData>
{
	private IActivityRewardData? RewardData;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? ItemLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action(OnClickButton)) };
	}

	protected override void OnStart()
	{
		ItemLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(2), InitGridItem);
	}

	private CommonItemSmallItemGrid InitGridItem()
	{
		return new CommonItemSmallItemGrid();
	}

	public override void Refresh(IActivityRewardData data, bool isSelected, int gridIndex)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		RewardData = data;
		if (data.NameTextArgs != null)
		{
			GetText(1).SetText(data.NameTextArgs[1] + "/" + data.NameTextArgs[0], true);
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "BossRushRewardText", new _003C_003Ez__ReadOnlySingleElementList<object>(data.NameTextArgs[0]));
		}
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(data.RewardState == EActivityRewardState.Enable);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(data.RewardState == EActivityRewardState.Disabled);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(data.RewardState == EActivityRewardState.Claimed);
		}
		List<TItem> data2 = ((data.RewardList != null) ? new List<TItem>(data.RewardList) : new List<TItem>());
		ItemLayout?.RefreshByData(data2);
	}

	private void OnClickButton()
	{
		RewardData?.ClickFunction?.Invoke();
	}
}
