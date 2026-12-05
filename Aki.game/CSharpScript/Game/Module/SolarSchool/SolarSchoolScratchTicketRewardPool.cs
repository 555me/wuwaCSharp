using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolScratchTicketRewardPool : IExtractionPoolHandler<int[]>
{
	private Dictionary<int, int> pool = new Dictionary<int, int>();

	private int total;

	public bool HasItem()
	{
		return pool.Count > 0;
	}

	public int[] GetItem()
	{
		if (pool.Count == 0 || total <= 0)
		{
			return null;
		}
		int num = Random.Shared.Next(0, total);
		int num2 = 0;
		foreach (KeyValuePair<int, int> item in pool)
		{
			num2 += item.Value;
			if (num < num2)
			{
				int key = item.Key;
				int value = item.Value;
				total--;
				if (value <= 1)
				{
					pool.Remove(key);
				}
				else
				{
					pool[key] = value - 1;
				}
				return new int[2] { key, value };
			}
		}
		return null;
	}

	public void PutItem(int[] item)
	{
		pool.Add(item[0], item[1]);
		total += item[1];
	}

	public void Clear()
	{
		pool.Clear();
		total = 0;
	}
}
