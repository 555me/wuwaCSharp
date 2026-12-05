using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class RankTabItem : GridProxyAbstract<TowerDefenceDefine.ETabType>
{
	private class ERankTabItem
	{
		public const int Toggle = 0;

		public const int Text = 1;
	}

	private TowerDefenseRankViewModel ParentModel;

	private TowerDefenceDefine.ETabType TabType;

	protected override void OnRegisterComponent()
	{
		ParentModel = OpenParam as TowerDefenseRankViewModel;
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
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
