using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseRankTabItemV2 : GridProxyAbstract<TowerDefenceDefine.ETabType>
{
	private class ETabItemComponent
	{
		public const int Toggle = 0;

		public const int TitleTxt = 1;

		public const int RedDotItem = 2;
	}

	private TowerDefenceDefine.ETabType TabType;

	private TowerDefenseRankViewModelV2 ParentModel;

	protected override void OnRegisterComponent()
	{
		ParentModel = OpenParam as TowerDefenseRankViewModelV2;
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(ToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)(() => ParentModel.TabItemCanExecuteChange(TabType)));
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void ToggleClick(EToggleState toggleState)
	{
		ParentModel.TabItemToggle(TabType);
	}

	public override object GetKey(TowerDefenceDefine.ETabType data, int displayIndex)
	{
		return data;
	}

	public override void Refresh(TowerDefenceDefine.ETabType data, bool isSelected, int gridIndex)
	{
		TabType = data;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), TowerDefenceDefine.tabText[data]);
	}

	public void SetToggleState(bool isActive, bool bFire = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(isActive ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, bFire, false, false);
		}
	}
}
