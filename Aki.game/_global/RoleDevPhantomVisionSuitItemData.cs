using System.Collections.Generic;

public class RoleDevPhantomVisionSuitItemData
{
	private int IdInternal;

	private string NameInternal = "";

	private int CostInternal;

	private string ButtonNameInternal = "";

	private List<IPhantomMonsterItemData> MonsterDataListInternal = new List<IPhantomMonsterItemData>();

	private List<IDropRewardItemData> RewardDataListInternal = new List<IDropRewardItemData>();

	private int DungeonIdInternal;

	private int FetterGroupIdInternal;

	private int RoleIdInternal;

	private List<int> RecommendGroupIdsInternal = new List<int>();

	private EVisionSuitItemType ItemTypeInternal;

	private string TypeIconInternal = "";

	public int Id => IdInternal;

	public string Name => NameInternal;

	public int Cost => CostInternal;

	public string ButtonName => ButtonNameInternal;

	public List<IPhantomMonsterItemData> MonsterDataList => MonsterDataListInternal;

	public List<IDropRewardItemData> RewardDataList => RewardDataListInternal;

	public int DungeonId => DungeonIdInternal;

	public int FetterGroupId => FetterGroupIdInternal;

	public int RoleId => RoleIdInternal;

	public List<int> RecommendGroupIds => RecommendGroupIdsInternal;

	public EVisionSuitItemType ItemType => ItemTypeInternal;

	public string TypeIcon => TypeIconInternal;

	public void InitByBaseData(int id, EVisionSuitItemType itemType, string name, int cost, string buttonName, string typeIcon)
	{
		IdInternal = id;
		ItemTypeInternal = itemType;
		NameInternal = name;
		CostInternal = cost;
		ButtonNameInternal = buttonName;
		TypeIconInternal = typeIcon;
	}

	public void SetItemType(EVisionSuitItemType itemType)
	{
		ItemTypeInternal = itemType;
	}

	public void SetMonsterDataList(List<IPhantomMonsterItemData> dataList)
	{
		MonsterDataListInternal = new List<IPhantomMonsterItemData>(dataList);
	}

	public void SetRewardDataList(List<IDropRewardItemData> dataList)
	{
		RewardDataListInternal = new List<IDropRewardItemData>(dataList);
	}

	public void AddMonsterDataItem(IPhantomMonsterItemData dataItem)
	{
		MonsterDataListInternal.Add(dataItem);
	}

	public void AddRewardDataItem(IDropRewardItemData dataItem)
	{
		RewardDataListInternal.Add(dataItem);
	}

	public void SetDungeonId(int dungeonId)
	{
		DungeonIdInternal = dungeonId;
	}

	public void SetFetterGroupInfo(int fetterGroupId, int roleId, List<int>? recommendGroupIds = null)
	{
		FetterGroupIdInternal = fetterGroupId;
		RoleIdInternal = roleId;
		RecommendGroupIdsInternal = recommendGroupIds ?? new List<int>();
	}
}
