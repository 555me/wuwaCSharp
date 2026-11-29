using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FurnitureAreaLockTipItem : UiPanelBase
{
	private Action? JumpCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnJumpButtonClick)) };
	}

	public void Refresh(string content, Action jumpCallback)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), content);
		JumpCallback = jumpCallback;
	}

	private void OnJumpButtonClick()
	{
		JumpCallback?.Invoke();
	}
}
