using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class FloroRanchTechGridPanel : UiPanelBase, IGridProxy<List<FloroRanchTechnologyData>>
{
	private class EComponents
	{
		public const int Pos1 = 0;

		public const int Pos2 = 1;

		public const int Pos3 = 2;
	}

	private readonly List<FloroRanchTechNodeItem> TechNodeItemList = new List<FloroRanchTechNodeItem>();

	public Action<FloroRanchTechNodeItem> OnSelectTechNode = (FloroRanchTechNodeItem technologyNode) =>
	{
	};

	public IScrollViewDelegate<IGridProxy<List<FloroRanchTechnologyData>>, List<FloroRanchTechnologyData>> ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void Refresh(List<FloroRanchTechnologyData> dataList, bool isSelected, int gridIndex)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		foreach (FloroRanchTechnologyData data in dataList)
		{
			UUIItem item = GetItem(data.Row);
			FloroRanchTechNodeItem floroRanchTechNodeItem = null;
			if (data.Row < TechNodeItemList.Count)
			{
				floroRanchTechNodeItem = TechNodeItemList[data.Row];
			}
			if (floroRanchTechNodeItem != null)
			{
				floroRanchTechNodeItem.Refresh();
				continue;
			}
			FloroRanchTechNodeItem techNode = new FloroRanchTechNodeItem(item, data, RootItem);
			UniTaskExtensions.ContinueWith(techNode.CreateThenShowByResourceIdAsync("UiItem_PastureSkillA", item), (Action)(() =>
			{
				techNode.OnClickCallback = OnSelectTechNode;
				techNode.Refresh();
			}));
			while (TechNodeItemList.Count <= data.Row)
			{
				TechNodeItemList.Add(null);
			}
			TechNodeItemList[data.Row] = techNode;
		}
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object? GetKey(List<FloroRanchTechnologyData> data, int gridIndex)
	{
		return null;
	}
}
