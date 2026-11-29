using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class DropCatchGameplayHelper
{
	public static IAliasTable BuildAliasTable(Dictionary<int, int> itemWeightMap)
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		int num = 0;
		foreach (KeyValuePair<int, int> item in itemWeightMap)
		{
			list.Add(item.Key);
			list2.Add(item.Value);
			num += item.Value;
		}
		if (num < 100)
		{
			list.Add(-1);
			list2.Add(100 - num);
			num = 100;
		}
		int count = list.Count;
		float[] array = new float[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = (float)(list2[i] * count) / (float)num;
		}
		int[] array2 = new int[count];
		int[] array3 = new int[count];
		int num2 = -1;
		int num3 = count;
		for (int j = 0; j < count; j++)
		{
			if (array[j] < 1f)
			{
				array3[++num2] = j;
			}
			else
			{
				array3[--num3] = j;
			}
		}
		while (num2 >= 0 && num3 < count)
		{
			int num4 = array3[num2--];
			int num5 = (array2[num4] = array3[num3++]);
			array[num5] = array[num5] + array[num4] - 1f;
			if (array[num5] < 1f)
			{
				array3[++num2] = num5;
			}
			else
			{
				array3[--num3] = num5;
			}
		}
		while (num3 < count)
		{
			array[array3[num3++]] = 1f;
		}
		while (num2 >= 0)
		{
			array[array3[num2--]] = 1f;
		}
		return new IAliasTable
		{
			Prob = array,
			Alias = array2,
			Items = list.ToArray(),
			ItemWeights = list2.ToArray()
		};
	}

	public static int SampleFromAliasTable(IAliasTable table)
	{
		int num = table.Items.Length;
		int num2 = (int)Math.Floor(new Random().NextDouble() * (double)num);
		if (!((float)new Random().NextDouble() < table.Prob[num2]))
		{
			return table.Items[table.Alias[num2]];
		}
		return table.Items[num2];
	}

	public static void CalculateBounds(Vector2D pos, Vector2D size, IDropCatchBounds outBounds)
	{
		outBounds.Left = pos.X - size.X / 2.0;
		outBounds.Right = pos.X + size.X / 2.0;
		outBounds.Top = pos.Y + size.Y / 2.0;
		outBounds.Bottom = pos.Y - size.Y / 2.0;
	}
}
