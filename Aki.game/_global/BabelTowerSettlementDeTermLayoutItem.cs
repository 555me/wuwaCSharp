using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class BabelTowerSettlementDeTermLayoutItem : GridProxyAbstract<int[]>
{
	private class EComponents
	{
		public const int DeTermHorizontalLayout = 0;
	}

	public AUIBaseActor? TemplateActor;

	private GenericLayout<BabelTowerSettlementDeTermItem, int>? DeTermLayout;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIHorizontalLayout));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		DeTermLayout = new GenericLayout<BabelTowerSettlementDeTermItem, int>((UUILayoutBase)(object)GetHorizontalLayout(0), CreateDeTermItem, TemplateActor);
	}

	private BabelTowerSettlementDeTermItem CreateDeTermItem()
	{
		return new BabelTowerSettlementDeTermItem();
	}

	public override void Refresh(int[] data, bool isSelected, int gridIndex)
	{
		DeTermLayout?.RefreshByData(new List<int>(data));
	}

	public void SetLayoutPadding(FMargin padding)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GetHorizontalLayout(0).SetPadding(padding);
	}
}
