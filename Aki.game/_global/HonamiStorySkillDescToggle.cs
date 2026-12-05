using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStorySkillDescToggle : UiPanelBase
{
	private enum EToggle
	{
		Tog,
		Txt
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickedToggle)) };
	}

	protected override void OnStart()
	{
		RefreshState();
	}

	public void RefreshState()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(HonamiStoryModel.Instance.GetSkillDescMode() ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
	}

	private void OnClickedToggle(EToggleState toggleState)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		bool skillDescMode = extendToggle != null && (int)extendToggle.GetToggleState() == 1;
		HonamiStoryModel.Instance.SetSkillDescMode(skillDescMode);
	}
}
