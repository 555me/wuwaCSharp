using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTagDetailItem : GridProxyAbstract<int>
{
	private enum EComponent
	{
		BackGroundItem,
		TagIcon,
		TagName,
		TagDesc,
		BackGroundItem2
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem))
		};
	}

	public override void Refresh(int tagId, bool isSelected, int gridIndex)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleTagConfig = RoleConfig.Instance.GetRoleTagConfig(tagId);
		if (!roleTagConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)59, "RoleTagSmallIconItem无效tagId", new ReadOnlySpan<(string, object)>(("TagId", (object)tagId)));
			return;
		}
		GetItem(0).SetUIActive(gridIndex % 2 == 0);
		GetItem(4).SetUIActive(gridIndex % 2 == 1);
		UUISprite sprite = GetSprite(1);
		RoleTag value = roleTagConfig.Value;
		SetSpriteByPath(value.TagIcon, sprite, setSize: false);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		value = roleTagConfig.Value;
		instance.SetLocalTextNew(text, value.TagName);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(3);
		value = roleTagConfig.Value;
		instance2.SetLocalTextNew(text2, value.TagDesc);
	}
}
