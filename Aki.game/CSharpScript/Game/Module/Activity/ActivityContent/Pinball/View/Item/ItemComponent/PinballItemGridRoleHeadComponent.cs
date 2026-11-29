using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item.ItemComponent;

public class PinballItemGridRoleHeadComponent : PinballItemGridComponentBase
{
	private enum EComponent
	{
		TexRoleIcon
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override string? OnGetResourceId()
	{
		return "UiItem_ItemBaseRole";
	}

	protected override void OnRefresh(params object[] args)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)args[0];
		if (num == 0)
		{
			SetActive(visibility: false);
			return;
		}
		Nullable val = PinballConfig.Instance?.GetPinballRoleConfigById(num);
		if (!val.HasValue)
		{
			Log.Instance.Error((ELogModule)335, (ELogAuthor)88, "星弹奇游角色配置不存在", new ReadOnlySpan<(string, object)>(("roleId", (object)num)));
			SetActive(visibility: false);
		}
		else
		{
			SetActive(visibility: true);
			PinballRoleConfig value = val.Value;
			TrySetTextureByPath(value.SmallIcon, GetTexture(0));
		}
	}
}
