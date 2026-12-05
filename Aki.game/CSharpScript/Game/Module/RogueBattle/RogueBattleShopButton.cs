using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleShopButton : UiPanelBase
{
	private Action? ButtonFunction;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnBtnClick)) };
	}

	protected override void OnBeforeDestroy()
	{
		ButtonFunction = null;
	}

	private void OnBtnClick()
	{
		ButtonFunction?.Invoke();
	}

	public void SetFunction(Action buttonFunction)
	{
		ButtonFunction = buttonFunction;
	}

	public void SetText(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId, args);
	}

	public void SetCostText(string text, bool? useChangeColor = null)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		UUIText text2 = GetText(4);
		text2.SetText(text, true);
		if (useChangeColor.HasValue)
		{
			bool value = useChangeColor.Value;
			Nullable val = ((UUIItem)text2).changeColor;
			((UUIItem)text2).SetChangeColor(value, ref val);
		}
	}

	public void SetCostItem(int itemId)
	{
		SetItemIcon(GetTexture(3), itemId);
	}

	public void SetInteractive(bool bActive)
	{
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(bActive);
	}
}
