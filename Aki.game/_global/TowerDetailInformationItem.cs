using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TowerDetailInformationItem : UiPanelBase
{
	private class EChildType
	{
		public const int AttirbuteText = 0;

		public const int BuffItem = 1;

		public const int MonsterItem = 2;

		public const int AttributeItem = 3;
	}

	private TowerDetailInformationBuffItem? BuffItem;

	private TowerDetailInformationMonsterItem? MonsterItem;

	public TowerDetailInformationItem(UUIItem uiItem)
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
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		BuffItem = new TowerDetailInformationBuffItem(GetItem(1));
		MonsterItem = new TowerDetailInformationMonsterItem(GetItem(2));
	}

	private void HideAllView()
	{
		GetItem(1).SetUIActive(false);
		GetItem(2).SetUIActive(false);
	}

	public void Update(TowerInformationData data)
	{
		HideAllView();
		if (data.Type == ETowerDetailInformationType.Buff)
		{
			GetItem(1).SetUIActive(true);
			BuffItem.Update(data.TowerDetailBuffData);
		}
		else
		{
			GetItem(2).SetUIActive(true);
			MonsterItem.Update(data.MonsterData, data.Type);
		}
		RefreshAttributeText(data);
		RefreshAttributeItem(data.Type);
	}

	protected override void OnBeforeDestroy()
	{
		MonsterItem.Destroy();
		MonsterItem = null;
		BuffItem.Destroy();
		BuffItem = null;
	}

	private void RefreshAttributeText(TowerInformationData data)
	{
		GetText(0).SetText(data.Title, true);
	}

	private void RefreshAttributeItem(ETowerDetailInformationType type)
	{
		bool uIActive = false;
		if (type == ETowerDetailInformationType.Buff || type == ETowerDetailInformationType.Monster)
		{
			uIActive = true;
		}
		GetItem(3).SetUIActive(uIActive);
	}
}
