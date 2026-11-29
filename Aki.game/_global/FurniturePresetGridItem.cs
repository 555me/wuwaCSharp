using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FurniturePresetGridItem : GridProxyAbstract<IFurniturePresetGridItemData>
{
	private IFurniturePresetGridItemData? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
		};
	}

	public override void Refresh(IFurniturePresetGridItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		UpdateItemsVisible();
		RefreshDetail();
	}

	private void UpdateItemsVisible()
	{
		bool uIActive = Data?.IsLock ?? false;
		bool uIActive2 = Data?.IsFinished ?? false;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive2);
		}
	}

	public void RefreshDetail()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		IFurniturePresetGridItemData? data = Data;
		object obj;
		if (data == null)
		{
			obj = null;
		}
		else
		{
			Furniture furnitureConfig = data.FurnitureConfig;
			obj = furnitureConfig.Name;
		}
		if (obj == null)
		{
			obj = "";
		}
		string textStringId = (string)obj;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textStringId);
	}
}
