using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Item;

public class DropCatchDropItem : GridProxyAbstract<int>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText))
		};
	}

	public override void Refresh(int cfgId, bool isSelected, int gridIndex)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		Nullable dropCatchDropItemById = DropCatchConfig.Instance.GetDropCatchDropItemById(cfgId);
		if (dropCatchDropItemById.HasValue)
		{
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(gridIndex % 2 == 0);
			}
			DropCatchDropItem value = dropCatchDropItemById.Value;
			SetSpriteByPath(value.Icon, GetSprite(2), setSize: false);
			value = dropCatchDropItemById.Value;
			bool flag = value.EffectType == 1;
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(flag ? "SP_GoldCatchItemBgRed" : "SP_GoldCatchItemBgGreen");
			SetSpriteByPath(resourcePath, GetSprite(1), setSize: false);
			UUIText? text = GetText(3);
			value = dropCatchDropItemById.Value;
			text.ShowTextNew(value.Name);
			UUIText? text2 = GetText(4);
			value = dropCatchDropItemById.Value;
			text2.ShowTextNew(value.Desc);
		}
	}
}
