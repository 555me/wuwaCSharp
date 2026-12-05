using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Google.Protobuf.Collections;

public class VisionFetterRecommendInfo
{
	private const int COST_BITS = 4;

	private const int COST_MASK = 15;

	private const int PLAN_ID_GROUP_SHIFT = 16;

	private const int PLAN_ID_SUB_MASK = 65535;

	private int FetterGroupId;

	private int FetterGroupSubId;

	private int Usage;

	private EFetterGroupType FetterGroupType;

	private List<IVisionFetterCount> CountList;

	private List<ICostCombinationData> CostCombinations;

	private readonly List<MainPhantomRecommendInfo> MainPhantomList = new List<MainPhantomRecommendInfo>();

	public VisionFetterRecommendInfo()
	{
		CountList = new List<IVisionFetterCount>();
		CostCombinations = new List<ICostCombinationData>();
	}

	public int GetRecommendFetterGroupId()
	{
		return FetterGroupId;
	}

	public int GetSpecialFetterSubGroupId()
	{
		return FetterGroupSubId;
	}

	public int GetPlanId()
	{
		return EncodePlanId(FetterGroupId, FetterGroupSubId);
	}

	public int GetUsage()
	{
		return Usage;
	}

	public string GetUsageText()
	{
		double num = (double)(Usage - Usage % 10) / 100.0;
		if (Usage != 0)
		{
			return num.ToString("F1") + "%";
		}
		return "";
	}

	public List<IVisionFetterCount> GetFetterCountList()
	{
		return CountList;
	}

	public EFetterGroupType GetFetterType()
	{
		return FetterGroupType;
	}

	public List<ICostCombinationData> GetCostCombinations()
	{
		return CostCombinations;
	}

	public List<MainPhantomRecommendInfo> GetMainPhantomList()
	{
		return MainPhantomList;
	}

	public void Phrase(PhantomFetterRecommendInfo data)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		PhraseIdAndCount(data);
		Usage = data.Usage;
		PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(FetterGroupId);
		FetterGroupType = (EFetterGroupType)fetterGroupById.FetterType;
		PhraseCostCombinations(data);
		PhraseMainPhantoms(data);
	}

	private void PhraseMainPhantoms(PhantomFetterRecommendInfo data)
	{
		MainPhantomList.Clear();
		RepeatedField<MainPhantomRecommendInfo> mainPhantomRecommendInfos = data.MainPhantomRecommendInfos;
		if (mainPhantomRecommendInfos == null || mainPhantomRecommendInfos.Count == 0)
		{
			return;
		}
		foreach (MainPhantomRecommendInfo item in mainPhantomRecommendInfos)
		{
			MainPhantomRecommendInfo mainPhantomRecommendInfo = new MainPhantomRecommendInfo();
			mainPhantomRecommendInfo.Phrase(item);
			MainPhantomList.Add(mainPhantomRecommendInfo);
		}
		MainPhantomList.Sort((MainPhantomRecommendInfo a, MainPhantomRecommendInfo b) => b.GetUsage() - a.GetUsage());
	}

	private void PhraseCostCombinations(PhantomFetterRecommendInfo data)
	{
		CostCombinations = new List<ICostCombinationData>();
		RepeatedField<CostCombinationInfo> costCombinationInfos = data.CostCombinationInfos;
		if (costCombinationInfos == null || costCombinationInfos.Count == 0)
		{
			return;
		}
		foreach (CostCombinationInfo item in costCombinationInfos)
		{
			int costId = item.CostId;
			CostCombinations.Add(new CostCombinationData
			{
				CostId = costId,
				Costs = DecodeCostId(costId),
				Usage = item.Usage
			});
		}
	}

	public static List<int> DecodeCostId(int costId)
	{
		List<int> list = new List<int>();
		for (int num = 28; num >= 0; num -= 4)
		{
			int num2 = (costId >>> num) & 0xF;
			if (num2 > 0)
			{
				list.Add(num2);
			}
		}
		return list;
	}

	public static int EncodePlanId(int fetterGroupId, int fetterGroupSubId)
	{
		if (fetterGroupSubId <= 0)
		{
			return fetterGroupId;
		}
		return (fetterGroupId << 16) | (fetterGroupSubId & 0xFFFF);
	}

	private void PhraseIdAndCount(PhantomFetterRecommendInfo data)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		CountList = new List<IVisionFetterCount>();
		RepeatedField<PhantomFetterGroupInfo> phantomFetterGroupInfos = data.PhantomFetterGroupInfos;
		if (phantomFetterGroupInfos.Count < 2 || phantomFetterGroupInfos.Count > 3)
		{
			Log.Instance.Error((ELogModule)59, (ELogAuthor)76, "推荐的套装羁绊数量异常，请确认配置与统计", default(ReadOnlySpan<(string, object)>));
		}
		int? num = null;
		int? num2 = null;
		foreach (PhantomFetterGroupInfo item2 in phantomFetterGroupInfos)
		{
			int phantomFetterGroupId = item2.PhantomFetterGroupId;
			int countNeed = item2.CountNeed;
			PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(phantomFetterGroupId);
			if (fetterGroupById.FetterType == 1)
			{
				num = phantomFetterGroupId;
			}
			else
			{
				num2 = phantomFetterGroupId;
			}
			if (!fetterGroupById.FetterMap().TryGetValue(countNeed, out var value))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Group", phantomFetterGroupId);
				buffer[1] = ("Count", countNeed);
				instance.Error((ELogModule)59, (ELogAuthor)76, "推荐的套装没有对应的羁绊效果", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				VisionFetterCount item = new VisionFetterCount
				{
					GroupId = phantomFetterGroupId,
					Count = countNeed,
					FetterId = value
				};
				CountList.Add(item);
			}
		}
		FetterGroupId = num ?? ((phantomFetterGroupInfos.Count > 0) ? phantomFetterGroupInfos[0].PhantomFetterGroupId : 0);
		FetterGroupSubId = (num.HasValue ? num2.GetValueOrDefault() : 0);
	}

	public List<int> BuildFetterList()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (IVisionFetterCount fetterCount in GetFetterCountList())
		{
			hashSet.Add(fetterCount.GroupId);
		}
		List<int> list = new List<int>(hashSet);
		list.Sort((int a, int b) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(a);
			PhantomFetterGroup fetterGroupById2 = PhantomBattleConfig.Instance.GetFetterGroupById(b);
			return (fetterGroupById.FetterType != fetterGroupById2.FetterType) ? (fetterGroupById2.FetterType - fetterGroupById.FetterType) : (b - a);
		});
		return list;
	}

	public List<IVisionNewRecommendFetterItemData> BuildFetterItemDataList()
	{
		Dictionary<int, IVisionNewRecommendFetterItemData> dictionary = new Dictionary<int, IVisionNewRecommendFetterItemData>();
		foreach (IVisionFetterCount fetterCount in GetFetterCountList())
		{
			if (dictionary.TryGetValue(fetterCount.GroupId, out var value))
			{
				value.Count = Math.Max(value.Count, fetterCount.Count);
				continue;
			}
			value = new VisionNewRecommendFetterItemData
			{
				GroupId = fetterCount.GroupId,
				Count = fetterCount.Count
			};
			dictionary[fetterCount.GroupId] = value;
		}
		List<IVisionNewRecommendFetterItemData> list = new List<IVisionNewRecommendFetterItemData>(dictionary.Values);
		list.Sort((IVisionNewRecommendFetterItemData a, IVisionNewRecommendFetterItemData b) =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(a.GroupId);
			PhantomFetterGroup fetterGroupById2 = PhantomBattleConfig.Instance.GetFetterGroupById(b.GroupId);
			return (fetterGroupById.FetterType != fetterGroupById2.FetterType) ? (fetterGroupById2.FetterType - fetterGroupById.FetterType) : (b.GroupId - a.GroupId);
		});
		return list;
	}
}
