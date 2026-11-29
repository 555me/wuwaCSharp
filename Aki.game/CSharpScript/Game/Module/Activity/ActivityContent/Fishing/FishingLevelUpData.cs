using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingLevelUpData
{
	public readonly int AddExp;

	public readonly int LastExp;

	public readonly int LastLevel;

	public int CurrentLevel;

	private readonly List<int> ExpMaxList = new List<int>();

	public FishingLevelUpData(int lastExp, int currentExp)
	{
		InitExpMaxList();
		AddExp = currentExp - lastExp;
		LastLevel = GetLevelByExp(lastExp);
		CurrentLevel = GetLevelByExp(currentExp);
		LastExp = lastExp - ExpMaxList[LastLevel - 1];
	}

	private void InitExpMaxList()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<FishingReputation> readOnlyList = FishingConfig.Instance?.GetAllFishingReputation();
		if (readOnlyList == null)
		{
			return;
		}
		foreach (FishingReputation item in readOnlyList)
		{
			FishingReputation current = item;
			ExpMaxList.Add(current.Exp);
		}
	}

	private int GetLevelByExp(int exp)
	{
		int result = 0;
		int i = 0;
		for (int count = ExpMaxList.Count; i < count; i++)
		{
			int num = ExpMaxList[i];
			if (exp < num)
			{
				return result;
			}
			result = i + 1;
		}
		return result;
	}

	public int GetMaxExpByLevel(int level)
	{
		if (level >= ExpMaxList.Count)
		{
			return ExpMaxList[ExpMaxList.Count - 1] - ExpMaxList[ExpMaxList.Count - 2];
		}
		if (level <= 0)
		{
			return 0;
		}
		return ExpMaxList[level] - ExpMaxList[level - 1];
	}

	public bool IsLevelUp()
	{
		return CurrentLevel > LastLevel;
	}

	public bool IsCurrentLevelMax()
	{
		return CurrentLevel == ExpMaxList.Count;
	}
}
