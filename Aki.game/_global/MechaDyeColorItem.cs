using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MechaDyeColorItem : GridProxyAbstract<MechaDyeColorItemData>
{
	private enum EComponent
	{
		RootItem,
		ColorSprite,
		DefaultPnl
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIItem))
		};
	}

	public override void Refresh(MechaDyeColorItemData data, bool isSelected, int gridIndex)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(data.IsDefault);
		}
		UUISprite sprite = GetSprite(1);
		if (sprite != null)
		{
			Nullable dyeColorConfig = MechaSystemConfig.Instance.GetDyeColorConfig(data.DyeColorId);
			object obj;
			if (!dyeColorConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				MechaDyeColor valueOrDefault = dyeColorConfig.GetValueOrDefault();
				obj = valueOrDefault.ColorValue;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			string text = (string)obj;
			if (string.IsNullOrEmpty(text))
			{
				Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "机甲染色未配颜色值", new ReadOnlySpan<(string, object)>(("染色Id", (object)data.DyeColorId)));
			}
			else
			{
				((UUIItem)sprite).SetColor(MechaSystemUtil.GetDyeColorDisplayColor((text.Length == 6) ? (text + "FF") : text));
			}
		}
	}
}
