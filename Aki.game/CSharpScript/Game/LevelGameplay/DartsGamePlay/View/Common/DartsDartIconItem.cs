using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Common;

public class DartsDartIconItem : UiPanelBase
{
	private enum EComponent
	{
		Icon,
		Name,
		Locked,
		New
	}

	private int DartItemIdInternal;

	public int DartItemId => DartItemIdInternal;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void Refresh(DartsDartDisplayData data)
	{
		DartItemIdInternal = data.DartItemId;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.NameTextId);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(!data.IsUnlocked);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(data.IsNew);
		}
		if (data.IconPath.Length > 0)
		{
			SetTextureByPath(data.IconPath, GetTexture(0));
		}
	}

	public void Clear()
	{
		DartItemIdInternal = 0;
	}
}
