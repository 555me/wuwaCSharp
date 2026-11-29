using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WeeklyRogueTagItem : GridProxyAbstract<int>
{
	private enum EComponents
	{
		SpriteBg,
		TxtTag
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText))
		};
	}

	public override void Refresh(int tagId, bool isSelected, int gridIndex)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueWeekTagConfig = WeeklyRogueConfig.Instance.GetRogueWeekTagConfig(tagId);
		if (rogueWeekTagConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			RogueWeekTag value = rogueWeekTagConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			UUISprite? sprite = GetSprite(0);
			value = rogueWeekTagConfig.Value;
			((UUIItem)sprite).SetColor(FColor.FromHex(value.Color));
		}
	}
}
