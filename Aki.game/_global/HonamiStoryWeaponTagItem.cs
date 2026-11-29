using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class HonamiStoryWeaponTagItem : GridProxyAbstract<int>
{
	private enum EHonamiStoryWeaponTagItemComponent
	{
		BgSprite,
		DescText
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText))
		};
	}

	public override void Refresh(int pluginId, bool isSelected, int gridIndex)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Nullable pluginTag = HonamiStoryConfig.Instance.GetPluginTag(pluginId);
		if (pluginTag.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			HonamiStoryPluginTag value = pluginTag.Value;
			instance.SetLocalTextNew(text, value.Name);
			UUISprite? sprite = GetSprite(0);
			value = pluginTag.Value;
			((UUIItem)sprite).SetColor(FColor.FromHex(value.Color));
		}
	}
}
