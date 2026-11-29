using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TowerDetailInformationMonsterSubItem : UiPanelBase
{
	private enum EChildType
	{
		NameText,
		LevelText,
		MonsterIcon,
		RoleItem
	}

	private int MonsterInfoId;

	private int ShowLevel;

	public TowerDetailInformationMonsterSubItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
	}

	public void Update(int data, int level)
	{
		MonsterInfoId = data;
		ShowLevel = level;
		RefreshView();
	}

	private void RefreshView()
	{
		string monsterName = MonsterInfoConfig.Instance.GetMonsterName(MonsterInfoId);
		GetText(0).SetText(monsterName, true);
		string text = ShowLevel.ToString();
		GetText(1).SetText(text, true);
		string monsterIcon = MonsterInfoConfig.Instance.GetMonsterIcon(MonsterInfoId);
		SetTextureByPath(monsterIcon, GetTexture(2));
	}
}
