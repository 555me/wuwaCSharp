using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class DrinksQTEButton : UiPanelBase
{
	private static class EBtn
	{
		public const int Btn = 0;

		public const int SpriteBar = 1;
	}

	public Action? OnClickedCb;

	protected bool CanClick;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickedBtn)) };
	}

	protected override void OnStart()
	{
		SetSelfActive(isActive: true);
	}

	public void SetSelfActive(bool isActive)
	{
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			sprite.SetFillAmount((float)(isActive ? 1 : 0));
		}
		CanClick = isActive;
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(isActive);
		}
	}

	public void OnTick(float percent)
	{
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			sprite.SetFillAmount(Math.Max(0f, percent));
		}
		if (percent <= 0f)
		{
			OnClickedBtn();
		}
	}

	public void OnClickedBtn()
	{
		if (OnClickedCb != null && CanClick)
		{
			CanClick = false;
			OnClickedCb();
		}
	}
}
