using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TowerDetailInformationBuffSubItem : UiPanelBase
{
	private enum EChildType
	{
		Icon,
		BuffName,
		Desc
	}

	private TowerDetailBuff? Data;

	public TowerDetailInformationBuffSubItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Update(TowerDetailBuff data)
	{
		Data = data;
		RefreshView();
	}

	private void RefreshView()
	{
		string desc = Data.Desc;
		GetText(2).SetText(desc, true);
		string name = Data.Name;
		GetText(1).SetText(name, true);
		string iconPath = Data.IconPath;
		if (iconPath == "" || iconPath == null)
		{
			if (StringUtils.IsEmpty(iconPath))
			{
				((UUIItem)GetTexture(0)).SetUIActive(false);
				return;
			}
			SetTextureByPath(iconPath, GetTexture(0));
			((UUIItem)GetTexture(0)).SetUIActive(true);
		}
	}
}
