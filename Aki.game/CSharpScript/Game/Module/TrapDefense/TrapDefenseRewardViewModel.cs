using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseRewardViewModel
{
	public ETrapDefenseRewardType CurSelectRewardType;

	private readonly List<Action<ETrapDefenseRewardType>> OnSelectRewardTypeChangeDelegates = new List<Action<ETrapDefenseRewardType>>();

	public static TrapDefenseRewardViewModel Create()
	{
		return new TrapDefenseRewardViewModel();
	}

	public void Clear()
	{
		CurSelectRewardType = ETrapDefenseRewardType.Default;
		OnSelectRewardTypeChangeDelegates.Clear();
	}

	public void RegisterOnSelectRewardTypeChange(Action<ETrapDefenseRewardType> @delegate)
	{
		if (!OnSelectRewardTypeChangeDelegates.Contains(@delegate))
		{
			OnSelectRewardTypeChangeDelegates.Add(@delegate);
		}
	}

	public void UnregisterOnSelectRewardTypeChange(Action<ETrapDefenseRewardType> @delegate)
	{
		int num = OnSelectRewardTypeChangeDelegates.IndexOf(@delegate);
		if (num >= 0)
		{
			OnSelectRewardTypeChangeDelegates.RemoveAt(num);
		}
	}

	public void SetCurSelectRewardType(ETrapDefenseRewardType type)
	{
		if (CurSelectRewardType != type)
		{
			CurSelectRewardType = type;
			NotifyOnSelectRewardTypeChange(type);
		}
	}

	public List<TrapDefenseRewardTabData> GetRewardTypeDataList()
	{
		List<TrapDefenseRewardTabData> list = new List<TrapDefenseRewardTabData>();
		for (int i = 1; i < 5; i++)
		{
			ETrapDefenseRewardType type = (ETrapDefenseRewardType)i;
			if (TrapDefenseModel.Instance.RewardData.GetRewardListByType(type).Count != 0)
			{
				list.Add(new TrapDefenseRewardTabData(type));
			}
		}
		return list;
	}

	private void NotifyOnSelectRewardTypeChange(ETrapDefenseRewardType type)
	{
		foreach (Action<ETrapDefenseRewardType> onSelectRewardTypeChangeDelegate in OnSelectRewardTypeChangeDelegates)
		{
			onSelectRewardTypeChangeDelegate(type);
		}
	}
}
