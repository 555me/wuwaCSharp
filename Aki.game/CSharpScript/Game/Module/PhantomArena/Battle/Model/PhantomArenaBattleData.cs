using System.Collections.Generic;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Model;

public class PhantomArenaBattleData
{
	private readonly Dictionary<int, long> NpcMonsterEntityIncIdMap = new Dictionary<int, long>();

	private readonly Dictionary<int, long> PlayerEntityIncIdListMap = new Dictionary<int, long>();

	private readonly Dictionary<long, PhantomCardData> EntityIdCardDataMap = new Dictionary<long, PhantomCardData>();

	public CustomPromise? PrepareLoadingPromise;

	public void SetNpcMonsterEntityData(Dictionary<int, long> data)
	{
		NpcMonsterEntityIncIdMap.Clear();
		foreach (KeyValuePair<int, long> datum in data)
		{
			int key = datum.Key;
			long num = MathUtils.Instance.LongToNumber(datum.Value);
			NpcMonsterEntityIncIdMap[key] = num;
			PhantomCardData cardDataByFightId = PhantomArenaBattleModel.Instance.OpponentData.GetCardDataByFightId(key);
			if (cardDataByFightId != null)
			{
				EntityIdCardDataMap[num] = cardDataByFightId;
			}
		}
	}

	public void SetPlayerEntityData(Dictionary<int, long> data)
	{
		PlayerEntityIncIdListMap.Clear();
		foreach (KeyValuePair<int, long> datum in data)
		{
			int key = datum.Key;
			long num = MathUtils.Instance.LongToNumber(datum.Value);
			PlayerEntityIncIdListMap[key] = num;
			PhantomCardData cardDataByFightId = PhantomArenaBattleModel.Instance.OwnData.GetCardDataByFightId(key);
			if (cardDataByFightId != null)
			{
				EntityIdCardDataMap[num] = cardDataByFightId;
			}
		}
	}

	public List<long> GetNpcEntityIdList()
	{
		List<long> list = new List<long>();
		foreach (long value in NpcMonsterEntityIncIdMap.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public List<long> GetPlayerEntityIdList()
	{
		List<long> list = new List<long>();
		foreach (long value in PlayerEntityIncIdListMap.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public List<long> GetPlayerEntityIdListBySort()
	{
		List<long> playerEntityIdList = GetPlayerEntityIdList();
		playerEntityIdList.Sort(SortByCost);
		return playerEntityIdList;
	}

	public List<long> GetNpcEntityIdListBySort()
	{
		List<long> npcEntityIdList = GetNpcEntityIdList();
		npcEntityIdList.Sort(SortByCost);
		return npcEntityIdList;
	}

	public List<long> GetAllEntityIdList()
	{
		List<long> list = new List<long>();
		list.AddRange(GetNpcEntityIdList());
		list.AddRange(GetPlayerEntityIdList());
		return list;
	}

	public PhantomCardData GetCardDataByEntityId(long entityId)
	{
		if (!EntityIdCardDataMap.ContainsKey(entityId))
		{
			return null;
		}
		return EntityIdCardDataMap[entityId];
	}

	public void CreatePrepareLoadingPromise()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		PrepareLoadingPromise = new CustomPromise();
	}

	public void FinishPrepareLoadingPromise()
	{
		CustomPromise? prepareLoadingPromise = PrepareLoadingPromise;
		if (prepareLoadingPromise != null)
		{
			prepareLoadingPromise.SetResult();
		}
		PrepareLoadingPromise = null;
	}

	public void Clear()
	{
		NpcMonsterEntityIncIdMap.Clear();
		PlayerEntityIncIdListMap.Clear();
		EntityIdCardDataMap.Clear();
	}

	private int SortByCost(long aEntityId, long bEntityId)
	{
		PhantomCardData phantomCardData = (EntityIdCardDataMap.ContainsKey(aEntityId) ? EntityIdCardDataMap[aEntityId] : null);
		PhantomCardData phantomCardData2 = (EntityIdCardDataMap.ContainsKey(bEntityId) ? EntityIdCardDataMap[bEntityId] : null);
		if (phantomCardData == null || phantomCardData2 == null)
		{
			return -1;
		}
		if (phantomCardData.ConfigCost == phantomCardData2.ConfigCost)
		{
			return -1;
		}
		return phantomCardData2.ConfigCost - phantomCardData.ConfigCost;
	}
}
