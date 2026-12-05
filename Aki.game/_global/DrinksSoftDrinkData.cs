using System.Collections.Generic;
using Aki.Config;

public class DrinksSoftDrinkData
{
	protected Dictionary<int, int> CountMap = new Dictionary<int, int>();

	protected Dictionary<int, int[]> FlavorRange = new Dictionary<int, int[]>();

	private readonly int _id;

	public int Id => _id;

	public DrinksSoftDrinkData(int id)
	{
		_id = id;
	}

	public void UpdateConfig(int count, int configId)
	{
		CountMap[count] = configId;
	}

	public Dictionary<int, int[]> GetFlavorRange()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (FlavorRange.Count > 0)
		{
			return FlavorRange;
		}
		foreach (KeyValuePair<int, int> item in CountMap)
		{
			int value = item.Value;
			DrinksDrinkBase value2 = DrinksConfig.Instance.GetDrinkBase(value).Value;
			foreach (KeyValuePair<int, int> item2 in value2.Flavor())
			{
				int key = item2.Key;
				int value3 = item2.Value;
				if (!FlavorRange.TryGetValue(key, out int[] value4))
				{
					FlavorRange[key] = new int[2] { value3, value3 };
					continue;
				}
				int num = value4[0];
				int num2 = value4[1];
				if (value3 < num)
				{
					FlavorRange[key] = new int[2] { value3, num2 };
				}
				else if (value3 > num2)
				{
					FlavorRange[key] = new int[2] { num, value3 };
				}
			}
		}
		return FlavorRange;
	}

	public int GetMenuBaseId()
	{
		return CountMap[1];
	}

	public int[] GetAllBaseId()
	{
		int[] array = ((CountMap.Count == 2) ? new int[2] : new int[3]);
		foreach (KeyValuePair<int, int> item in CountMap)
		{
			array[item.Key - 1] = item.Value;
		}
		return array;
	}
}
