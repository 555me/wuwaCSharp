using System.Collections.Generic;
using System.Linq;
using Aki.Protocol;

public abstract class RouletteListDataBase
{
	public List<int> RouletteIdListServer = new List<int>(new int[8]);

	public int ExtraItemIdServer;

	public int EquipExploreSkillIdServer;

	public abstract ERouletteType RouletteType { get; }

	public abstract ERoulettePriority Priority { get; }

	public abstract List<int> GetRouletteIdList();

	public abstract int GetExtraItemId();

	public abstract int GetEquipExploreSkillId();

	public abstract void Init();

	public abstract void Clear();

	public abstract bool IsActivate();

	public abstract bool IsRouletteReplace();

	public abstract bool IsRouletteOpen();

	public abstract bool IsMainRouletteCanOpenView(bool checkTips);

	public virtual void UpdateData(ExploreSkillRoulette exploreList)
	{
		RouletteIdListServer = ((IEnumerable<int>)exploreList.SkillIds).ToList();
		ExtraItemIdServer = exploreList.ExtraItemId;
		EquipExploreSkillIdServer = exploreList.ExploreSkill;
	}

	public bool IsFirstExplorePriority()
	{
		return RouletteModel.Instance.GetCurrentExploreRouletteListData().RouletteType == RouletteType;
	}

	public bool IsExploreSkillIdAllowEquip(int skillId)
	{
		if (!RouletteModel.Instance.UnlockExploreSkillDataMap.TryGetValue(skillId, out var value))
		{
			return false;
		}
		return NoLinq.Contains<int>(value.GetRouletteTypeBytes(), (int)RouletteType);
	}

	public IRouletteListSaveData GetRouletteListSaveData()
	{
		return new RouletteListSaveData
		{
			RouletteType = RouletteType,
			RouletteIdList = new List<int>(RouletteIdListServer),
			ExtraItemId = ExtraItemIdServer,
			EquipExploreSkillId = EquipExploreSkillIdServer
		};
	}

	public abstract Dictionary<ERouletteGridType, List<AssemblyGridData>> CreateAssemblyGridData();

	public abstract int? GetRouletteGridId(int index, ERouletteGridType type, bool useDisplay);

	public abstract RouletteMainViewProxyBase GetRouletteMainViewProxy();

	public abstract List<(List<int>, ERouletteComponentNode, ERouletteGridType)> GetRouletteDataMap();
}
