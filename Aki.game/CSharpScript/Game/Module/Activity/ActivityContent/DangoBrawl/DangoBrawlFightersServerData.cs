using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlFightersServerData
{
	private readonly Dictionary<int, DangoBrawlFighterServerData> FighterMap = new Dictionary<int, DangoBrawlFighterServerData>();

	private readonly Dictionary<DangoBrawlProType, int> SelfFightPreAttrDic = new Dictionary<DangoBrawlProType, int>();

	public void Init(IReadOnlyList<DangoBrawlFighterInfo> data)
	{
		FighterMap.Clear();
		SelfFightPreAttrDic.Clear();
		UpdateFighters(data);
	}

	public void UpdateFighters(IReadOnlyList<DangoBrawlFighterInfo> newData)
	{
		CachePreAttrs();
		FighterMap.Clear();
		foreach (DangoBrawlFighterInfo newDatum in newData)
		{
			FighterMap[newDatum.FighterUId] = new DangoBrawlFighterServerData(newDatum);
		}
	}

	public DangoBrawlFighterServerData? GetFighter(int uid)
	{
		if (!FighterMap.TryGetValue(uid, out DangoBrawlFighterServerData value))
		{
			return null;
		}
		return value;
	}

	public List<DangoBrawlFighterServerData> GetAllFighter()
	{
		return new List<DangoBrawlFighterServerData>(FighterMap.Values);
	}

	public DangoBrawlFighterServerData? GetSelfFighter()
	{
		return GetAllFighter().Find((DangoBrawlFighterServerData f) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)f.Camp == 0;
		});
	}

	public int GetPreAttr(DangoBrawlProType proType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected I4, but got Unknown
		if (SelfFightPreAttrDic.TryGetValue(proType, out var value))
		{
			return value;
		}
		return GetSelfFighter()?.GetAttr((int)proType) ?? 0;
	}

	public void CachePreAttrs()
	{
		DangoBrawlFighterServerData selfFighter = GetSelfFighter();
		if (selfFighter != null)
		{
			SelfFightPreAttrDic[(DangoBrawlProType)0] = selfFighter.MaxHp;
			SelfFightPreAttrDic[(DangoBrawlProType)2] = selfFighter.Cost;
		}
	}

	public int GetMaxHpDelta()
	{
		int num = GetSelfFighter()?.MaxHp ?? 0;
		int preAttr = GetPreAttr((DangoBrawlProType)0);
		return num - preAttr;
	}

	public int GetCostDelta()
	{
		int num = GetSelfFighter()?.Cost ?? 0;
		int preAttr = GetPreAttr((DangoBrawlProType)2);
		return num - preAttr;
	}
}
