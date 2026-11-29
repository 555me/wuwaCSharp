using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;

internal class DropItemListItem : GridProxyAbstract<IDropItemListItemData>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIArtText))
		};
	}

	public override void Refresh(IDropItemListItemData data, bool isSelected, int gridIndex)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		UUIArtText? artText = GetArtText(2);
		if (artText != null)
		{
			artText.SetText(data.Count.ToString());
		}
		Nullable dropCatchDropItemById = DropCatchConfig.Instance.GetDropCatchDropItemById(data.Id);
		if (!dropCatchDropItemById.HasValue)
		{
			Log.Instance.Error((ELogModule)327, (ELogAuthor)88, "获取掉落物配置失败", new ReadOnlySpan<(string, object)>(("Id", (object)data.Id)));
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		DropCatchDropItem value = dropCatchDropItemById.Value;
		instance.TrySetLocalTextNew(text, value.Name);
		value = dropCatchDropItemById.Value;
		TrySetSpriteByPath(value.Icon, GetSprite(0), setSize: false);
	}
}
