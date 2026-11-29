using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingBranchSelectBtnItem : UiPanelBase
{
	private class EBranchSelect
	{
		public const int Btn = 0;

		public const int UpgradeState = 1;

		public const int TxtTitle = 2;

		public const int RedDot = 3;
	}

	public Action OnClickCb;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedBtn));
		BtnBindInfo = list2;
	}

	private void OnClickedBtn()
	{
		if (OnClickCb != null)
		{
			OnClickCb();
		}
	}

	public void RefreshButton(TrapDefenseBuildingDevelopItemData data)
	{
		ITrapDefenseMachineIdInfo trapDefenseMachineIdInfo = TrapDefenseModel.Instance.DecomposeMachineId(data.Id);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(trapDefenseMachineIdInfo.Branch == 0);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(trapDefenseMachineIdInfo.Branch > 0);
		}
		string textStringId = ((trapDefenseMachineIdInfo.Branch > 0) ? data.GetBranchDesc() : "TowerDefense_Building_BranchSelection_Text");
		string[] branchDescArgs = data.GetBranchDescArgs();
		LguiUtil.Instance.SetLocalTextNew(GetText(2), textStringId, branchDescArgs);
	}
}
