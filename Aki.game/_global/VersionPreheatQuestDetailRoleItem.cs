using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class VersionPreheatQuestDetailRoleItem : UiPanelBase
{
	private class ERoleComponent
	{
		public const int RoleIconTexture = 0;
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

	public void RefreshExternal(string iconPath)
	{
		SetTextureByPath(iconPath, GetTexture(0));
	}
}
