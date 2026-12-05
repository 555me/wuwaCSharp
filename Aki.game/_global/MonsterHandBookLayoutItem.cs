using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class MonsterHandBookLayoutItem : UiPanelBase
{
	public Action<UUIExtendToggle, int, bool>? OnClickCallBack;

	private GenericLayout<MonsterHandBookMonsterItem, int>? GridLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIGridLayout)) };
	}

	protected override void OnStart()
	{
		GridLayout = new GenericLayout<MonsterHandBookMonsterItem, int>((UUILayoutBase)(object)GetGridLayout(0), InitItem);
	}

	private MonsterHandBookMonsterItem InitItem()
	{
		return new MonsterHandBookMonsterItem
		{
			OnClickCallBack = OnClickCallBack
		};
	}

	public void Update(int[] dataList)
	{
		if (GridLayout == null)
		{
			return;
		}
		GridLayout.RefreshByData(new List<int>(dataList), () =>
		{
			foreach (MonsterHandBookMonsterItem item in GridLayout?.GetLayoutItemList() ?? new List<MonsterHandBookMonsterItem>())
			{
				if (item.HandBookId == HandBookModel.Instance.CurrentSelectMonsterHandBookId)
				{
					item.OnSelected(fireEvent: true);
					break;
				}
			}
		});
	}
}
