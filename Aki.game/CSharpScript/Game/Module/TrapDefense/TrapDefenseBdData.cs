using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBdData
{
	public int Id;

	public TrapDefenseBd Config;

	public int SumProgress;

	public readonly List<TrapDefenseBdBuffData> BdBuffDataList = new List<TrapDefenseBdBuffData>();

	public readonly Dictionary<int, TrapDefenseBdBuffData> BdBuffDataMap = new Dictionary<int, TrapDefenseBdBuffData>();

	public TrapDefenseBdBuffData? PreAddedBdBuffData;

	public bool IsUnlock;

	public static TrapDefenseBdData Create(TrapDefenseBd config)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		TrapDefenseBdData trapDefenseBdData = new TrapDefenseBdData(config.Id);
		trapDefenseBdData.Config = config;
		trapDefenseBdData.Init();
		return trapDefenseBdData;
	}

	private TrapDefenseBdData(int id)
	{
		Id = id;
		SumProgress = 1;
	}

	private void Init()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		foreach (TrapDefenseBdGroup item in TrapDefenseConfig.Instance.GetBdGroupListByBdId(Id))
		{
			TrapDefenseBdGroup current = item;
			TrapDefenseBdBuffData trapDefenseBdBuffData = TrapDefenseBdBuffData.Create(current);
			BdBuffDataList.Add(trapDefenseBdBuffData);
			BdBuffDataMap[current.Id] = trapDefenseBdBuffData;
		}
		SumProgress = Config.GoldBuffCount;
	}

	public bool IsActive()
	{
		foreach (TrapDefenseBdBuffData bdBuffData in BdBuffDataList)
		{
			if (bdBuffData.IsActive)
			{
				return true;
			}
		}
		return false;
	}

	public void SetUnlock(bool unlock)
	{
		IsUnlock = unlock;
	}

	public bool IsUnlockInTheUi()
	{
		TrapDefenseBdSumViewModel viewModelBdSum = TrapDefenseModel.Instance.ViewModelBdSum;
		if (viewModelBdSum != null && viewModelBdSum.IsInstance)
		{
			return true;
		}
		return IsUnlock;
	}

	public List<TrapDefenseBdBuffData> GetGoldQualityBuffDataList()
	{
		return GetQualityBuffDataList(ETrapDefenseBdBuffQuality.Gold);
	}

	public List<TrapDefenseBdBuffData> GetQualityBuffDataList(ETrapDefenseBdBuffQuality quality)
	{
		List<TrapDefenseBdBuffData> list = new List<TrapDefenseBdBuffData>();
		foreach (TrapDefenseBdBuffData bdBuffData in BdBuffDataList)
		{
			if (bdBuffData.Config.Quality == (int)quality)
			{
				list.Add(bdBuffData);
			}
		}
		return list;
	}

	public int GetCurrentActiveProgressNum()
	{
		int num = 0;
		foreach (TrapDefenseBdBuffData bdBuffData in BdBuffDataList)
		{
			num += bdBuffData.GetActiveBdProgressNum();
		}
		return num;
	}

	public List<ITrapDefenseBdProgressInfo> GetBdProgressInfoList()
	{
		List<ITrapDefenseBdProgressInfo> list = new List<ITrapDefenseBdProgressInfo>();
		int currentActiveProgressNum = GetCurrentActiveProgressNum();
		(int, ETrapDefenseResKey) bdProgressArrowPos = GetBdProgressArrowPos(currentActiveProgressNum);
		int item = bdProgressArrowPos.Item1;
		ETrapDefenseResKey item2 = bdProgressArrowPos.Item2;
		for (int i = 0; i < SumProgress; i++)
		{
			list.Add(new TrapDefenseBdProgressInfo
			{
				BdData = this,
				IsActive = (i < currentActiveProgressNum),
				IsShowQualityArrow = (i + 1 == item),
				QualityArrowRes = item2
			});
		}
		return list;
	}

	public (int, ETrapDefenseResKey) GetBdProgressArrowPos(int activeNum)
	{
		if (Config.PurpleBuffCount > activeNum)
		{
			return (Config.PurpleBuffCount, ETrapDefenseResKey.BdProgressArrowQualityPurple);
		}
		return (Config.GoldBuffCount, ETrapDefenseResKey.BdProgressArrowQualityGold);
	}

	public ETrapDefenseBdBuffQuality GetCurActiveQualityPool()
	{
		int currentActiveProgressNum = GetCurrentActiveProgressNum();
		if (Config.PurpleBuffCount > currentActiveProgressNum)
		{
			return ETrapDefenseBdBuffQuality.Blue;
		}
		if (Config.GoldBuffCount > currentActiveProgressNum)
		{
			return ETrapDefenseBdBuffQuality.Purple;
		}
		return ETrapDefenseBdBuffQuality.Gold;
	}

	public void SetPreAddedBuff(TrapDefenseBdBuffData? buff = null)
	{
		PreAddedBdBuffData = buff;
	}

	public (bool, ETrapDefenseBdBuffQuality) PreAddedBuffIsActiveNewQuality(int preAdd = -1)
	{
		if (IsZeroBdType())
		{
			return (false, ETrapDefenseBdBuffQuality.Purple);
		}
		int num = ((preAdd == -1) ? ((PreAddedBdBuffData != null) ? 1 : 0) : preAdd);
		int num2 = GetCurrentActiveProgressNum() + num;
		if (num2 == Config.PurpleBuffCount)
		{
			return (true, ETrapDefenseBdBuffQuality.Purple);
		}
		if (num2 == Config.GoldBuffCount)
		{
			return (true, ETrapDefenseBdBuffQuality.Gold);
		}
		if (num2 < Config.PurpleBuffCount)
		{
			return (false, ETrapDefenseBdBuffQuality.Blue);
		}
		if (num2 < Config.GoldBuffCount)
		{
			return (false, ETrapDefenseBdBuffQuality.Purple);
		}
		return (false, ETrapDefenseBdBuffQuality.Gold);
	}

	public int GetSumProgressForStageMode(int addNum = 0)
	{
		if (GetCurrentActiveProgressNum() + addNum >= Config.PurpleBuffCount)
		{
			return Config.GoldBuffCount;
		}
		return Config.PurpleBuffCount;
	}

	public bool IsZeroBdType()
	{
		return Config.Id == 0;
	}

	public string GetShowActorLabelStr()
	{
		int id = Id;
		int purpleBuffCount = Config.PurpleBuffCount;
		int goldBuffCount = Config.GoldBuffCount;
		int count = BdBuffDataList.Count;
		bool value = IsActive();
		bool isUnlock = IsUnlock;
		return $"BdDesc_{id}_Gold-{goldBuffCount}_Purple-{purpleBuffCount}_BuffLen-{count}_Active-{value}_Unlock-{isUnlock}";
	}

	public IReadOnlyList<TrapDefenseBdBuffData> GetBdBuffShowListForSumView()
	{
		TrapDefenseBdSumViewModel viewModelBdSum = TrapDefenseModel.Instance.ViewModelBdSum;
		if (viewModelBdSum != null && viewModelBdSum.IsInstance)
		{
			List<TrapDefenseBdBuffData> list = new List<TrapDefenseBdBuffData>();
			foreach (TrapDefenseBdBuffData bdBuffData in BdBuffDataList)
			{
				if (bdBuffData.IsActive)
				{
					list.Add(bdBuffData);
				}
			}
			TrapDefenseBdBuffData[] array = list.ToArray();
			Array.Sort(array, SortBdBuffQuality);
			return array;
		}
		List<TrapDefenseBdBuffData> bdBuffDataList = BdBuffDataList;
		bdBuffDataList.Sort(SortBdBuffQuality);
		return bdBuffDataList;
	}

	public int SortBdBuffQuality(TrapDefenseBdBuffData a, TrapDefenseBdBuffData b)
	{
		int quality = a.Config.Quality;
		int quality2 = b.Config.Quality;
		if (quality != quality2)
		{
			return quality2 - quality;
		}
		return b.Id - a.Id;
	}
}
