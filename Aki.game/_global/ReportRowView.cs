using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ReportRowView : GridProxyAbstract<ReportPlayerInfo>
{
	private static class EReportRowDefine
	{
		public const int Describe = 0;

		public const int Toggle = 1;
	}

	protected Action<int>? ToggleFunction;

	public int Id;

	public override void Refresh(ReportPlayerInfo data, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		SetData(data);
		SetToggleState(isSelected);
	}

	public override void OnSelected(bool fireEvent)
	{
		ToggleFunction(Id);
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action<EToggleState>(ToggleClick)) };
	}

	protected void ToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ToggleFunction(Id);
		}
		else
		{
			ToggleFunction(-1);
		}
	}

	public void SetData(ReportPlayerInfo data)
	{
		Id = data.Id;
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text, data.Reason);
	}

	public void SetToggleFunction(Action<int> toggleFunction)
	{
		ToggleFunction = toggleFunction;
	}

	public void SetToggleState(bool isChecked)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(1).SetToggleState((EToggleState)(isChecked ? 1 : 0), true, false, false);
	}
}
