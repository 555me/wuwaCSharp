using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingDevelopBranchSelectItem : GridProxyAbstract<ITrapDefenseDevelopBranchSelectInfo>
{
	internal class EItem
	{
		public const int Desc = 0;

		public const int Toggle = 1;

		public const int Title = 2;
	}

	protected ITrapDefenseDevelopBranchSelectInfo Data;

	public Action<int> OnClickCb;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnClickedToggle));
		BtnBindInfo = list2;
	}

	public override void Refresh(ITrapDefenseDevelopBranchSelectInfo data, bool isSelected, int gridIndex)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		ITrapDefenseMachineIdInfo trapDefenseMachineIdInfo = TrapDefenseModel.Instance.DecomposeMachineId(data.Id);
		string branchName = TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetBranchName(trapDefenseMachineIdInfo.Branch);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), branchName);
		if (trapDefenseMachineIdInfo.MachineType == ETrapDefenseMachineType.Building)
		{
			Nullable buildingById = TrapDefenseConfig.Instance.GetBuildingById(data.Id);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(0);
			TrapDefenseBuilding value = buildingById.Value;
			string descDetail = value.DescDetail;
			value = buildingById.Value;
			instance.SetLocalTextNew(text, descDetail, value.DescArgs());
		}
		else
		{
			Nullable auxiliaryById = TrapDefenseConfig.Instance.GetAuxiliaryById(data.Id);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(0);
			TrapDefenseAuxiliary value2 = auxiliaryById.Value;
			string descDetail2 = value2.DescDetail;
			value2 = auxiliaryById.Value;
			instance2.SetLocalTextNew(text2, descDetail2, value2.DescArgs());
		}
		if (data.IsSelected)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(1);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)1, false, false, false);
			}
		}
		else
		{
			UUIExtendToggle? extendToggle2 = GetExtendToggle(1);
			if (extendToggle2 != null)
			{
				extendToggle2.SetToggleState((EToggleState)0, false, false, false);
			}
		}
	}

	public void UpdateSelected()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (Data.IsSelected)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(1);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)1, false, false, false);
			}
		}
		else
		{
			UUIExtendToggle? extendToggle2 = GetExtendToggle(1);
			if (extendToggle2 != null)
			{
				extendToggle2.SetToggleState((EToggleState)0, false, false, false);
			}
		}
	}

	private void OnClickedToggle(EToggleState state)
	{
		if (OnClickCb != null)
		{
			OnClickCb(Data.Id);
		}
	}
}
