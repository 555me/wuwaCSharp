using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameSettlementBadgeItem : UiPanelBase, IGridProxy<int>
{
	private enum EComponents
	{
		IconTexture,
		LockRoot,
		ActivationRoot,
		ShadeSprite
	}

	public IScrollViewDelegate<IGridProxy<int>, int>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetItem(1).SetUIActive(false);
		GetItem(2).SetUIActive(false);
		((UUIItem)GetSprite(3)).SetUIActive(false);
	}

	public void Refresh(int badgeConfigId, bool isSelected, int gridIndex)
	{
		GridIndex = gridIndex;
		string itemIcon = DiceGamePresentationConfig.GetItemIcon(badgeConfigId);
		UUITexture texture = GetTexture(0);
		bool flag = DiceGamePresentationConfig.IsValidAssetPath(itemIcon);
		((UUIItem)texture).SetUIActive(flag);
		if (flag)
		{
			SetTextureByPath(itemIcon, texture);
		}
	}

	public void Clear()
	{
		((UUIItem)GetTexture(0)).SetUIActive(false);
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(int badgeConfigId, int gridIndex)
	{
		return gridIndex;
	}
}
