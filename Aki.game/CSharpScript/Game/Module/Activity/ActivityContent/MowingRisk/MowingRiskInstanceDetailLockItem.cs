using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingRiskInstanceDetailLockItem : UiPanelBase
{
	private static class ELockComponent
	{
		public const int LockSprite = 0;

		public const int LockDescriptionText = 1;

		public const int FunctionButton = 2;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent))
		};
	}

	public void RefreshExternalByData(IMowingRiskInstanceDetailLockItemData data)
	{
		UUIText text = GetText(1);
		if (!string.IsNullOrEmpty(data.LockDescriptionTextId))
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
