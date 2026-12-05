using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common.RoleDevelop;

public class RoleDevelopItemRoleBadge : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void SetRoleHeadIconPath(string iconPath)
	{
		if (!StringUtils.IsEmpty(iconPath))
		{
			UUITexture texture = GetTexture(0);
			if (texture != null)
			{
				SetTextureByPath(iconPath, texture);
			}
		}
	}
}
