using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTagMediumIconItem : GridProxyAbstract<int>
{
	private enum EComponent
	{
		TagBg,
		TagName,
		TagIcon
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite))
		};
	}

	public override void Refresh(int tagId, bool isSelected, int gridIndex)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleTagConfig = RoleConfig.Instance.GetRoleTagConfig(tagId);
		if (!roleTagConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)63, (ELogAuthor)59, "RoleTagMediumIconItem无效tagId", new ReadOnlySpan<(string, object)>(("TagId", (object)tagId)));
			return;
		}
		UUISprite sprite = GetSprite(2);
		UUIText text = GetText(1);
		UUISprite val = sprite;
		if (val != null)
		{
			((UUIItem)val).SetUIActive(false);
		}
		RoleTag value = roleTagConfig.Value;
		SetSpriteByPath(value.TagIcon, sprite, setSize: false, null, (bool _) =>
		{
			((UUIItem)sprite).SetUIActive(true);
		});
		LguiUtil instance = LguiUtil.Instance;
		value = roleTagConfig.Value;
		instance.SetLocalTextNew(text, value.TagName);
		value = roleTagConfig.Value;
		FColor color = FColor.FromHex(value.TagNameColor);
		((UUIItem)GetSprite(0)).SetColor(color);
		((UUIItem)sprite).SetColor(color);
		((UUIItem)text).SetColor(color);
	}
}
