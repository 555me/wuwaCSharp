using System;
using System.Collections.Generic;

public class SelectableExpData
{
	protected int ArrivedLevel;

	protected int ArrivedExp;

	protected float ArrivedFillAmount;

	protected int CurrentMaxExp;

	protected int CurrentLevel;

	protected int CurrentExp;

	protected int CurrentMaxLevel;

	protected int? LimitLevel = 0;

	protected int FrontExp;

	private bool IfNext;

	private int CurrentAddExp;

	protected Dictionary<int, int> MaxExpCacheMap = new Dictionary<int, int>();

	protected Func<int, int>? GetMaxExpFunction;

	private bool IsAddUp;

	public static SelectableExpData PhraseData(CommonIntensifyPropExpData source)
	{
		SelectableExpData selectableExpData = new SelectableExpData();
		if (source.MaxExpFunction != null)
		{
			selectableExpData.SetMaxExpFunction(source.MaxExpFunction);
		}
		selectableExpData.UpdateComponent(source.CurrentLevel, source.CurrentMaxLevel, source.CurrentExp);
		selectableExpData.UpdateExp(0);
		return selectableExpData;
	}

	public void UpdateComponent(int currentLevel, int currentMaxLevel, int currentExp, int? limitLevel = null, bool addUp = false)
	{
		ArrivedLevel = currentLevel;
		CurrentLevel = currentLevel;
		CurrentMaxLevel = currentMaxLevel;
		CurrentExp = currentExp;
		LimitLevel = limitLevel;
		IsAddUp = addUp;
		if (CurrentLevel == CurrentMaxLevel)
		{
			CurrentMaxExp = StageMaxExp(CurrentLevel - 1);
		}
		else
		{
			CurrentMaxExp = StageMaxExp(CurrentLevel);
		}
	}

	public bool UpdateExp(int newAddExp)
	{
		if (IsInMax() && newAddExp > FrontExp)
		{
			return false;
		}
		ForceUpdateExp(newAddExp);
		return true;
	}

	private void ForceUpdateExp(int newAddExp)
	{
		FrontExp = newAddExp;
		CurrentAddExp = newAddExp;
		IfNext = CurrentExp + newAddExp >= CurrentMaxExp;
		if (IfNext)
		{
			int newAddExp2 = CurrentExp + newAddExp - CurrentMaxExp;
			UpdateNextExp(newAddExp2, CurrentLevel + 1);
		}
		else
		{
			float fillAmount = (float)(CurrentExp + newAddExp) / (float)CurrentMaxExp;
			UpdateCurrentExp(newAddExp, CurrentLevel, fillAmount);
		}
	}

	protected void UpdateNextExp(int newAddExp, int level)
	{
		if (level >= CurrentMaxLevel)
		{
			UpdateCurrentExp(newAddExp, level, 1f);
			return;
		}
		if (!MaxExpCacheMap.TryGetValue(level, out var value))
		{
			value = GetMaxExpFunction(level);
			MaxExpCacheMap[level] = value;
		}
		if (newAddExp >= value)
		{
			UpdateNextExp(newAddExp - value, level + 1);
			return;
		}
		float fillAmount = (float)newAddExp / (float)value;
		UpdateCurrentExp(newAddExp, level, fillAmount);
	}

	protected void UpdateCurrentExp(int newAddExp, int nextLevel, float fillAmount)
	{
		ArrivedExp = newAddExp;
		ArrivedFillAmount = fillAmount;
		ArrivedLevel = nextLevel;
	}

	public int StageMaxExp(int level)
	{
		if (GetMaxExpFunction == null)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)10, "Unregistered SetMaxExpFunction CallBack", default(ReadOnlySpan<(string, object)>));
			return 0;
		}
		if (!MaxExpCacheMap.TryGetValue(level, out var value))
		{
			value = GetMaxExpFunction(level);
			MaxExpCacheMap[level] = value;
		}
		return value;
	}

	public int GetMaxExp(int level)
	{
		if (IsAddUp)
		{
			return AddUpMaxExp(level);
		}
		return StageMaxExp(level);
	}

	public int AddUpMaxExp(int level)
	{
		int num = 0;
		for (int i = 1; i <= level; i++)
		{
			num += StageMaxExp(i);
		}
		return num;
	}

	public bool IsInMax()
	{
		return ArrivedLevel == CurrentMaxLevel;
	}

	public int GetOverExp()
	{
		int expDistanceToMax = GetExpDistanceToMax();
		int num = CurrentAddExp - expDistanceToMax;
		if (num > 0)
		{
			return num;
		}
		return 0;
	}

	public bool GetIsAddUp()
	{
		return IsAddUp;
	}

	public void SetMaxExpFunction(Func<int, int> getMaxExpFunction)
	{
		GetMaxExpFunction = getMaxExpFunction;
	}

	public int GetCurrentLevel()
	{
		return CurrentLevel;
	}

	public int GetExpDistanceToMax()
	{
		return GetExpDistanceToLevel(CurrentMaxLevel);
	}

	public int GetExpDistanceToLevel(int targetLevel)
	{
		if (targetLevel <= CurrentLevel)
		{
			return 0;
		}
		int num = Math.Min(targetLevel, CurrentMaxLevel);
		int num2 = 0;
		for (int i = 0; i <= num - 1; i++)
		{
			num2 += StageMaxExp(i);
		}
		int num3 = 0;
		for (int j = 0; j <= CurrentLevel - 1; j++)
		{
			num3 += StageMaxExp(j);
		}
		return num2 - num3 - CurrentExp;
	}

	public int GetCurrentExp()
	{
		return CurrentExp;
	}

	public int GetCurrentMaxLevel()
	{
		return CurrentMaxLevel;
	}

	public int GetLimitLevel()
	{
		return LimitLevel.Value;
	}

	public int GetArrivedAddExp()
	{
		return ArrivedExp;
	}

	public float GetCurrentAddExp()
	{
		return CurrentAddExp;
	}

	public int GetArrivedLevel()
	{
		return ArrivedLevel;
	}

	public float GetArrivedFillAmount()
	{
		return ArrivedFillAmount;
	}

	public bool GetIfNext()
	{
		return IfNext;
	}
}
