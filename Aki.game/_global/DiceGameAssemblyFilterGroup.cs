using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal sealed class DiceGameAssemblyFilterGroup : DiceGameEntryGrid<DiceGameAssemblyFilterGroupData>
{
	private class EComponents
	{
		public const int TxtTitle = 0;

		public const int PnlGrid = 1;

		public const int ChoiceItem = 2;
	}

	private GenericLayout<DiceGameAssemblyFilterItem, DiceGameAssemblyFilterChoice>? Items;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUILayoutBase));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUILayoutBase? layoutBase = GetLayoutBase(1);
		Func<DiceGameAssemblyFilterItem> gridProxyCreateFunction = () => new DiceGameAssemblyFilterItem();
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		Items = new GenericLayout<DiceGameAssemblyFilterItem, DiceGameAssemblyFilterChoice>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	public override void Refresh(DiceGameAssemblyFilterGroupData data, bool isSelected, int gridIndex)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.Title);
		Items?.RefreshByData(data.Items);
	}

	public override object GetKey(DiceGameAssemblyFilterGroupData data, int gridIndex)
	{
		return data.FilterType;
	}
}
