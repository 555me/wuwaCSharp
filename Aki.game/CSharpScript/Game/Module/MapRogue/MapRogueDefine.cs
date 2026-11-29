using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueDefine
{
	public const int TYPE_EVENT_WEIGHT = 1000000;

	public const int THOUSANDTH_RATIO = 1000;

	public static int GridLocationToIndex(int x, int y, int width)
	{
		return y * width + x;
	}

	public static MapRogueMapPoint IndexToGridLocation(int index, int width)
	{
		int x = index % width;
		int y = (int)Math.Floor((double)index / (double)width);
		return new MapRogueMapPoint
		{
			X = x,
			Y = y
		};
	}

	public static int[] ParseNumbers(string input, string separator = "#")
	{
		string[] array = input.Split(separator);
		List<int> list = new List<int>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (int.TryParse(array2[i], out var result))
			{
				list.Add(result);
				continue;
			}
			return new int[0];
		}
		return list.ToArray();
	}

	public static bool InAxisAlignedDiamond(int x, int y, IGridRangeInfo info)
	{
		double num = Math.Abs((double)x - info.CenterX) / info.RadiusX;
		double num2 = Math.Abs((double)y - info.CenterY) / info.RadiusY;
		return num + num2 <= 1.0;
	}

	public static GridPopupView popupModelBaseGenerator(MapGridData gridData, MapRogueGameInfo gameInfo)
	{
		return new GridPopupView(gridData.GridEventType switch
		{
			EGridEventType.Blank => (GridPopupViewModelBase)new GridPopupViewModelBlank(gridData, gameInfo), 
			EGridEventType.Event => new GridPopupViewModelEvent(gridData, gameInfo), 
			EGridEventType.Battle => new GridPopupViewModelBattle(gridData, gameInfo), 
			EGridEventType.Boss => new GridPopupViewModelBoss(gridData, gameInfo), 
			_ => new GridPopupViewModelBlank(gridData, gameInfo), 
		});
	}
}
