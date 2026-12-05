using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.EnemyDetailBook;

public class KurotatoEnemyDetailBookInfoPanel : UiPanelBase
{
	private class EComponent
	{
		public const int ItemIconBox = 0;

		public const int TextName = 1;

		public const int TextType = 2;

		public const int TextSize = 3;

		public const int PanelBasePropertyLayout = 4;

		public const int ItemBaseProperty = 5;

		public const int PanelCharacteristicLayout = 6;

		public const int ItemCharacteristic = 7;

		public const int TextDesc = 8;

		public const int Line = 9;
	}

	protected KurotatoEnemyDetailBookMainView ParentView;

	private SmallItemGrid? Grid;

	private GenericLayout<KurotatoEnemyBasePropertyItem, KurotatoEnemyBasePropertyData>? BasePropertyLayout;

	private GenericLayout<KurotatoEnemyCharacteristicItem, KurotatoEnemyCharacteristicData>? CharacteristicLayout;

	private LevelSequencePlayer? LevelSequencePlayer;

	public KurotatoEnemyDetailBookInfoPanel(KurotatoEnemyDetailBookMainView parentView)
	{
		ParentView = parentView;
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Grid = new SmallItemGrid();
		Grid.Initialize(((UActorComponent)GetItem(0)).GetOwner());
		BasePropertyLayout = new GenericLayout<KurotatoEnemyBasePropertyItem, KurotatoEnemyBasePropertyData>((UUILayoutBase)(object)GetVerticalLayout(4), CreateBasePropertyItem);
		CharacteristicLayout = new GenericLayout<KurotatoEnemyCharacteristicItem, KurotatoEnemyCharacteristicData>((UUILayoutBase)(object)GetVerticalLayout(6), CreateCharacteristicItem);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public void RefreshMonsterInfoShow(KurotatoEnemyData? monsterData)
	{
		if (monsterData != null)
		{
			LevelSequencePlayer?.StopSequenceByKey("Select", needEvent: false, toLastFrame: true);
			LevelSequencePlayer?.PlayLevelSequenceByName("Select");
			PropSmallItemGrid parameters = new PropSmallItemGrid
			{
				Data = null,
				IconPath = monsterData.IconPath,
				QualityIcon = monsterData.GetQualityPathGrid()
			};
			Grid.ApplyPropSmallItemGrid(parameters);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), monsterData.Name);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), monsterData.GetRiskTypeText());
			LguiUtil.Instance.SetLocalTextNew(GetText(3), monsterData.GetBodyTypeText());
			bool flag = !string.IsNullOrEmpty(monsterData.Desc);
			((UUIItem)GetText(8)).SetUIActive(flag);
			if (flag)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(8), monsterData.Desc);
			}
			BasePropertyLayout.RefreshByData(monsterData.BasePropertyDataList);
			CharacteristicLayout.RefreshByData(monsterData.CharacteristicDataList);
			GetItem(9).SetUIActive(monsterData.CharacteristicDataList.Count > 0);
		}
	}

	private KurotatoEnemyBasePropertyItem CreateBasePropertyItem()
	{
		return new KurotatoEnemyBasePropertyItem();
	}

	private KurotatoEnemyCharacteristicItem CreateCharacteristicItem()
	{
		return new KurotatoEnemyCharacteristicItem();
	}
}
