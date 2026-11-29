using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardItemBlockOriginalData
{
	private readonly FishingItemInfo ServerData;

	public List<List<int>> PosDoublyList = new List<List<int>>();

	public List<List<int>> ValidDoublyList = new List<List<int>>();

	public readonly List<IPanelPos> PosDataList = new List<IPanelPos>();

	public IPanelPos ValidStartPos = new PanelPos
	{
		RowIndex = -1,
		ColIndex = -1
	};

	public int IncId => ServerData.IncrId;

	public int ItemId => ServerData.ItemId;

	public int Quality => ServerData.Quality;

	public int Size => ServerData.Size;

	public int Price => ServerData.Price;

	public int Cup
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected I4, but got Unknown
			return (int)ServerData.Cup;
		}
	}

	public FishingItemRotate Rotate
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ServerData.Rotate;
		}
	}

	public int PosX => ServerData.Pos.X;

	public int PosY => ServerData.Pos.Y;

	public bool IsCanSell => ServerData.Price > 0;

	public DockyardItemBlockOriginalData(FishingItemInfo data)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		ServerData = data;
		Nullable fishingItemConfig = FishingConfig.Instance.GetFishingItemConfig(ServerData.ItemId);
		FishingConfig instance = FishingConfig.Instance;
		FishingItem value = fishingItemConfig.Value;
		FishingGridItemShape fishingShapeConfig = instance.GetFishingShapeConfig(value.Shap);
		IntArray[] array = fishingShapeConfig.FillState();
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		int num4 = -1;
		int i = 0;
		for (int num5 = array.Length; i < num5; i++)
		{
			PosDoublyList.Add(new List<int>());
			int j = 0;
			for (int arrayIntLength = array[i].ArrayIntLength; j < arrayIntLength; j++)
			{
				int num6 = array[i].ArrayInt(j);
				PosDoublyList[i].Add(num6);
				PosDataList.Add(new PanelPos
				{
					RowIndex = i,
					ColIndex = j
				});
				if (num6 == 1)
				{
					num = ((num == -1) ? i : Math.Min(num, i));
					num2 = ((num2 == -1) ? i : Math.Max(num2, i));
					num3 = ((num3 == -1) ? j : Math.Min(num3, j));
					num4 = ((num4 == -1) ? j : Math.Max(num4, j));
				}
			}
		}
		ValidStartPos = new PanelPos
		{
			RowIndex = num,
			ColIndex = num3
		};
		for (int k = 0; k < num2 - num + 1; k++)
		{
			ValidDoublyList.Add(new List<int>());
			for (int l = 0; l < num4 - num3 + 1; l++)
			{
				ValidDoublyList[k].Add(PosDoublyList[k + num][l + num3]);
			}
		}
	}

	public FishingItemInfo GetServerData()
	{
		return ServerData;
	}
}
