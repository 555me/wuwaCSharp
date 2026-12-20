using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MechaFunctionButtonItem : UiPanelBase
{
	private enum EComponent
	{
		Button,
		IconSprite,
		NameText,
		RedDot
	}

	private ERedDotName? RedDotName;

	private Action? ClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickButton)) };
	}

	protected override void OnBeforeDestroy()
	{
		ClickCallback = null;
	}

	public void SetClickCallback(Action callback)
	{
		ClickCallback = callback;
	}

	public void SetRedDotVisible(bool isVisible)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(isVisible);
		}
	}

	public void BindGivenUid(ERedDotName redDotName, int uId)
	{
		UUIItem item = GetItem(3);
		if (item != null)
		{
			RedDotName = redDotName;
			RedDotController.Instance.BindRedDot(redDotName, item, null, uId);
		}
	}

	public void UnBindGivenUid(int uId)
	{
		UUIItem item = GetItem(3);
		if (item != null && RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, item, uId);
		}
	}

	private void OnClickButton()
	{
		ClickCallback?.Invoke();
	}
}
