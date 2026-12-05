using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorAlbumTabItem : UiPanelBase
{
	private int MaxNum;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem))
		};
	}

	public void SetTitle(string title)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.ShowTextNew(title);
		}
	}

	public void InitProgress(int curNum, int maxNum)
	{
		MaxNum = maxNum;
		SetCurProgress(curNum);
	}

	public void SetCurProgress(int curNum)
	{
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText($"{curNum}/{MaxNum}", true);
		}
	}

	public void SetSelected(bool isSelected)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
	}

	public void SetRedDotActive(bool hasRedDot)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(hasRedDot);
		}
	}
}
