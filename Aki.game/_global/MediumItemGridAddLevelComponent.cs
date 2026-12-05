using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class MediumItemGridAddLevelComponent : MediumItemGridComponent
{
	private class EAddLevelComponentDefine
	{
		public const int TextureIcon = 0;

		public const int TxtLevel = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemRogueRoleType";
	}

	protected override void OnRefresh(object? @params = null)
	{
		if (@params is int num)
		{
			if (num == 0)
			{
				SetActive(visibility: false);
				return;
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "Text_LevelShow_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
			SetActive(visibility: true);
		}
	}
}
