using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class DeviceInfoItem : GridProxyAbstract<DeviceInfoItemData>
{
	private DeviceInfoItemData? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	public override void Refresh(DeviceInfoItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		UpdateDisplay();
	}

	private void UpdateDisplay()
	{
		if (Data != null && !string.IsNullOrEmpty(Data.Name) && Data.GetInfoFunction != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), Data.Name);
			(string, bool) tuple = Data.GetInfoFunction();
			string item = tuple.Item1;
			bool item2 = tuple.Item2;
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(item, true);
			}
			if (!string.IsNullOrEmpty(Data.LowText))
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(2), Data.LowText);
			}
			UUIText text2 = GetText(2);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(item2);
			}
		}
	}
}
