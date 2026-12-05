using System.Collections.Generic;

public class RolePhantomData(int roleId) : RoleModuleDataBase(roleId)
{
	protected Dictionary<int, int> PhantomMap = new Dictionary<int, int>();

	private bool IsTrial;

	private readonly Dictionary<int, PhantomDataBase> DataMap = new Dictionary<int, PhantomDataBase>();

	private List<int> FettersList = new List<int>();

	public void RefreshPhantom(int key, int value)
	{
		PhantomMap[key] = value;
	}

	public void SetIsTrial(bool isTrial)
	{
		IsTrial = isTrial;
	}

	public void SetDataMap(int position, PhantomDataBase data)
	{
		DataMap[position] = data;
	}

	public Dictionary<int, PhantomDataBase> GetDataMap()
	{
		if (IsTrial)
		{
			return DataMap;
		}
		List<int> incrIdList = PhantomBattleModel.Instance.GetBattleDataById(RoleId).GetIncrIdList();
		if (incrIdList == null)
		{
			return DataMap;
		}
		int i = 0;
		for (int count = incrIdList.Count; i < count; i++)
		{
			int uniqueId = incrIdList[i];
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId);
			DataMap[i] = phantomBattleData;
		}
		return DataMap;
	}

	public List<int> GetIncrIdList()
	{
		return PhantomBattleModel.Instance.GetBattleDataById(RoleId).GetIncrIdList();
	}

	public PhantomDataBase? GetDataByIndex(int index)
	{
		if (!GetDataMap().TryGetValue(index, out PhantomDataBase value))
		{
			return null;
		}
		return value;
	}

	public VisionFetterData[] GetPhantomFettersData()
	{
		List<VisionFetterData> list = new List<VisionFetterData>();
		foreach (KeyValuePair<int, Dictionary<int, int>> item in GetPhantomFetterMap())
		{
			int key = item.Key;
			foreach (KeyValuePair<int, int> item2 in item.Value)
			{
				int key2 = item2.Key;
				int value = item2.Value;
				VisionFetterData visionFetterData = new VisionFetterData();
				visionFetterData.FetterGroupId = key;
				visionFetterData.FetterId = key2;
				visionFetterData.NeedActiveNum = value;
				visionFetterData.ActiveFetterGroupNum = value;
				visionFetterData.ActiveState = true;
				list.Add(visionFetterData);
			}
		}
		return list.ToArray();
	}

	public Dictionary<int, Dictionary<int, int>> GetPhantomFetterMap()
	{
		Dictionary<int, int> fetterGroupSuitMap = GetFetterGroupSuitMap();
		return PhantomBattleConfig.Instance.GetFetterMapResultBySuitMap(fetterGroupSuitMap);
	}

	public List<int> GetPhantomFettersList()
	{
		Dictionary<int, int> fetterGroupSuitMap = GetFetterGroupSuitMap();
		FettersList = PhantomBattleConfig.Instance.GetFetterResultBySuitMap(fetterGroupSuitMap);
		return FettersList;
	}

	private Dictionary<int, int> GetFetterGroupSuitMap()
	{
		Dictionary<int, PhantomDataBase> dataMap = GetDataMap();
		List<PhantomDataBase> list = new List<PhantomDataBase>();
		foreach (KeyValuePair<int, PhantomDataBase> item in dataMap)
		{
			_ = item.Key;
			PhantomDataBase value = item.Value;
			if (value != null)
			{
				list.Add(value);
			}
		}
		return PhantomDataBase.CalculateFetterByPhantomBattleData(list);
	}

	public void ClearPhantomFettersList()
	{
		FettersList.Clear();
	}
}
