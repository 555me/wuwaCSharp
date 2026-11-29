using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardPanelUtil
{
	public static (List<List<int>>, FishingItemRotate) RotateItemGridData(List<List<int>> itemBlock, FishingItemRotate currentRotateType)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		int count = itemBlock.Count;
		int count2 = itemBlock[0].Count;
		List<List<int>> list = new List<List<int>>();
		for (int i = 0; i < count2; i++)
		{
			list.Add(new List<int>());
			for (int num = count - 1; num >= 0; num--)
			{
				list[i].Add(itemBlock[num][i]);
			}
		}
		if ((int)currentRotateType == 3)
		{
			return (list, (FishingItemRotate)0);
		}
		return (list, (FishingItemRotate)(currentRotateType + 1));
	}

	public static List<List<int>> RotateOriginalPosData(List<List<int>> posData, FishingItemRotate rotate)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I4
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Invalid comparison between Unknown and I4
		int count = posData.Count;
		int count2 = posData[0].Count;
		List<List<int>> list = new List<List<int>>();
		if ((int)rotate == 0)
		{
			for (int i = 0; i < count; i++)
			{
				list.Add(new List<int>());
				for (int j = 0; j < count2; j++)
				{
					list[i].Add(posData[i][j]);
				}
			}
		}
		else if ((int)rotate == 1)
		{
			for (int k = 0; k < count2; k++)
			{
				list.Add(new List<int>());
				for (int num = count - 1; num >= 0; num--)
				{
					list[k].Add(posData[num][k]);
				}
			}
		}
		else if ((int)rotate == 2)
		{
			for (int l = 0; l < count; l++)
			{
				list.Add(new List<int>());
				for (int m = 0; m < count2; m++)
				{
					list[l].Add(posData[count - 1 - l][count2 - 1 - m]);
				}
			}
		}
		else
		{
			for (int n = 0; n < count2; n++)
			{
				list.Add(new List<int>());
				for (int num2 = 0; num2 < count; num2++)
				{
					list[n].Add(posData[num2][count2 - 1 - n]);
				}
			}
		}
		return list;
	}

	public static IPanelPosRange CreateAndDeepCopyItemRangePos(IPanelPosRange targetPos)
	{
		PanelPosRange panelPosRange = new PanelPosRange
		{
			RowStartIndex = -1,
			RowEndIndex = -1,
			ColStartIndex = -1,
			ColEndIndex = -1
		};
		DeepCopyItemRangePos(panelPosRange, targetPos);
		return panelPosRange;
	}

	public static void DeepCopyItemRangePos(IPanelPosRange original, IPanelPosRange targetPos)
	{
		original.RowStartIndex = targetPos.RowStartIndex;
		original.RowEndIndex = targetPos.RowEndIndex;
		original.ColStartIndex = targetPos.ColStartIndex;
		original.ColEndIndex = targetPos.ColEndIndex;
	}

	public static Vector2D CalculateOriginalPivot(int rowLength, int colLength)
	{
		Vector2D val = Vector2D.Create();
		if (rowLength == colLength)
		{
			val.Set(0.5, 0.5);
		}
		else if (Math.Abs(rowLength - colLength) % 2 == 0)
		{
			val.Set(0.5, 0.5);
		}
		else if (colLength % 2 == 1)
		{
			float num = ((float)colLength / 2f - 0.5f) / (float)colLength;
			val.Set((double)num, 0.5);
		}
		else
		{
			float num2 = ((float)rowLength / 2f - 0.5f) / (float)rowLength;
			val.Set(0.5, (double)num2);
		}
		return val;
	}

	public static FishingItemInfo CreateFishingItemInfo(DockyardItemBlockOriginalData data, FishingItemRotate rotate, IPanelPos leftTopPosInPanel)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		FishingItemInfo val = FishingItemInfo.Create();
		val.IncrId = data.IncId;
		val.ItemId = data.ItemId;
		val.Quality = data.Quality;
		val.Size = data.Size;
		val.Price = data.Price;
		val.Cup = (FishCup)data.Cup;
		val.Rotate = rotate;
		IntVector2D val2 = IntVector2D.Create();
		val2.X = leftTopPosInPanel.ColIndex;
		val2.Y = leftTopPosInPanel.RowIndex;
		val.Pos = val2;
		return val;
	}

	public static string GetTexturePathByCup(int cup)
	{
		return cup switch
		{
			0 => UiResourceConfig.Instance.GetResourcePath("T_IconCupSilver"), 
			1 => "", 
			_ => UiResourceConfig.Instance.GetResourcePath("T_IconCupGold"), 
		};
	}
}
