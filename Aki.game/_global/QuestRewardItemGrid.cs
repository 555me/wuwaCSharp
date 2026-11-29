using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class QuestRewardItemGrid : GridProxyAbstract<RewardItemData>
{
	private static class EChildComponentType
	{
		public const int ItemGrid = 0;

		public const int ItemNameText = 1;
	}

	public MediumItemGrid ItemGrid = new MediumItemGrid();

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ItemGrid.Initialize(((UActorComponent)GetItem(0)).GetOwner());
	}

	public override void Refresh(RewardItemData data, bool isSelected, int gridIndex)
	{
		ItemConfig config = data.GetConfig();
		int configId = data.ConfigId;
		PropMediumItemGrid parameters = new PropMediumItemGrid
		{
			Data = data,
			ItemConfigId = configId,
			BottomText = $"x{data.Count}",
			QualityType = (EQualityIconType)3
		};
		ItemGrid.Apply(parameters);
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.ShowTextNew(config.Name);
		}
	}
}
