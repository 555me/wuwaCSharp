using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PhantomManagerConfigNewSettingItem : GridProxyAbstract<IPhantomManagerConfigNewSettingInfo>
{
	private enum EDefine
	{
		TxtCostTitle,
		TxtCount,
		PanelGrid,
		BtnSetProperty
	}

	private IPhantomManagerConfigNewSettingInfo? CurData;

	private GenericLayout<PhantomManagerConfigNewPropItem, IPhantomManagerConfigNewSettingDetailInfo>? InfoLayout;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIGridLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		InfoLayout = new GenericLayout<PhantomManagerConfigNewPropItem, IPhantomManagerConfigNewSettingDetailInfo>((UUILayoutBase)(object)GetGridLayout(2), CreateItem);
	}

	public override void Refresh(IPhantomManagerConfigNewSettingInfo data, bool isSelected, int gridIndex)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		CurData = data;
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText($"COST{data.Cost}", true);
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText($"{data.Count}", true);
		}
		int[] phantomMainPropItemRefineAvailableIdList = PhantomBattleModel.Instance.GetPhantomMainPropItemRefineAvailableIdList(data.ItemId);
		List<IPhantomManagerConfigNewSettingDetailInfo> list = new List<IPhantomManagerConfigNewSettingDetailInfo>();
		int[] array = phantomMainPropItemRefineAvailableIdList;
		foreach (int id in array)
		{
			PhantomMainPropItem phantomMainPropertyItemId = PhantomBattleConfig.Instance.GetPhantomMainPropertyItemId(id);
			list.Add(new PhantomManagerConfigNewSettingDetailInfo
			{
				FetterId = data.FetterId,
				Cost = data.Cost,
				MainPropId = phantomMainPropertyItemId.PropId,
				IsEdit = data.IsEdit
			});
		}
		InfoLayout.RefreshByData(list, null, playGridAnim: true);
	}

	public void RefreshState(bool isEdit, bool needAnim = false)
	{
		foreach (PhantomManagerConfigNewPropItem layoutItem in InfoLayout.GetLayoutItemList())
		{
			layoutItem.RefreshState(isEdit, needAnim);
		}
	}

	private PhantomManagerConfigNewPropItem CreateItem()
	{
		return new PhantomManagerConfigNewPropItem();
	}
}
