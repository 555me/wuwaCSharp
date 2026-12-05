using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTagSmallIconItem : GridProxyAbstract<int>
{
	private enum EComponent
	{
		TagIcon
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUISprite)) };
	}

	public override void Refresh(int tagId, bool isSelected, int gridIndex)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleTagConfig = RoleConfig.Instance.GetRoleTagConfig(tagId);
		if (!roleTagConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)63, (ELogAuthor)59, "RoleTagSmallIconItem无效tagId", new ReadOnlySpan<(string, object)>(("TagId", (object)tagId)));
			return;
		}
		UUISprite sprite = GetSprite(0);
		SetActive(visibility: false);
		RoleTag value = roleTagConfig.Value;
		SetSpriteByPath(value.TagIcon, sprite, setSize: false, null, (bool _) =>
		{
			SetActive(visibility: true);
		});
	}
}
