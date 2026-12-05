using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Kurotato.View.Components;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Settlement;

internal class GridItem : SyncGridProxyAbstract<GridItemCellData>
{
	private class EGridComp
	{
		public const int SpriteEmpty = 0;

		public const int GridItem = 1;
	}

	public GridItemCellData Data;

	private readonly KurotatoWeaponSmallItemGrid GridItemInner = new KurotatoWeaponSmallItemGrid();

	private Action? OnClick;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GridItemInner.CreateThenShowByActor(((UActorComponent)GetItem(1)).GetOwner());
	}

	public override void Refresh(GridItemCellData data)
	{
		Data = data;
		OnClick = data.OnClick;
		if (data.Item.Type == EKurotatoCardType.None)
		{
			((UUIItem)GetSprite(0)).SetUIActive(true);
			GetItem(1).SetUIActive(false);
			return;
		}
		((UUIItem)GetSprite(0)).SetUIActive(false);
		GetItem(1).SetUIActive(true);
		GridItemInner.Refresh(data.Item);
		GridItemInner.BindCallback((IKurotatoSmallItemGridData d, EToggleState state, int gridIndex) =>
		{
			GridItemInner.SetSelected(bSelected: false);
			OnClick?.Invoke();
		});
	}
}
