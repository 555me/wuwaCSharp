using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class VisionRefineInvalidTips : UiPanelBase
{
	private enum EComponent
	{
		LockSprite,
		LockDescriptionText,
		FunctionButton
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
	}

	public void RefreshExternalByData(VisionRefineInvalidTipsData data)
	{
		UUIText text = GetText(1);
		if (data.LockDescriptionTextId != null)
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(text, data.LockDescriptionTextId, data.LockDescriptionTextArgs);
		}
		else if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}
}
