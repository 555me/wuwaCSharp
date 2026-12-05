using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class TowerBuffShowItem : GridProxyAbstract<long>
{
	private enum EChildType
	{
		Icon,
		Desc
	}

	private long CurrentBuffId;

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

	public override void Refresh(long data, bool isSelected, int gridIndex)
	{
		CurrentBuffId = data;
		RefreshView();
	}

	private void RefreshView()
	{
		string towerBuffDesc = TowerClimbConfig.Instance.GetTowerBuffDesc(CurrentBuffId);
		GetText(1).SetText(towerBuffDesc, true);
		string towerBuffIcon = TowerClimbConfig.Instance.GetTowerBuffIcon(CurrentBuffId);
		SetTextureByPath(towerBuffIcon, GetTexture(0));
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
	}
}
