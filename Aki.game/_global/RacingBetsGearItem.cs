using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RacingBetsGearItem : GridProxyAbstract<RacingBettingGear>
{
	private class EComponent
	{
		public const int Toggle = 0;

		public const int PercentNormalText = 1;

		public const int PercentSelectText = 2;
	}

	private RacingBettingGear Config;

	private Action<RacingBettingGear>? ClickGearItemCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChange);
		}
	}

	public override void Refresh(RacingBettingGear data, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Config = data;
		string text = $"{data.Odds}%";
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
		UUIText? text3 = GetText(2);
		if (text3 != null)
		{
			text3.SetText(text, true);
		}
		RefreshSelect(isSelected);
	}

	public override void OnSelected(bool fireEvent)
	{
		RefreshSelect(isSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		RefreshSelect(isSelected: false);
	}

	private void RefreshSelect(bool isSelected)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
	}

	public void BindClickGearItemCallBack(Action<RacingBettingGear> clickGearItemCallBack)
	{
		ClickGearItemCallBack = clickGearItemCallBack;
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		ClickGearItemCallBack?.Invoke(Config);
	}

	private bool CanToggleExecuteChange()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle == null)
		{
			return true;
		}
		return (int)extendToggle.GetToggleState() != 1;
	}
}
