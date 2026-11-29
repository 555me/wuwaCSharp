using System.Collections.Generic;

public class BabelTowerRankItemData
{
	public int Ranking;

	public string Name = "";

	public bool ShowName = true;

	public int HeadId;

	public int TowerLevel;

	public int PassStar;

	public int PassTime;

	public List<int> RoleIdList = new List<int>();

	public List<int> RoleLevelList = new List<int>();

	public bool IsMyRank;

	public bool HasData;

	public int TitleId;

	public int TitleStarLevel;

	public int PlayerId;

	public bool ShowRoleList;

	public void CopyFrom(BabelTowerRankItemData other)
	{
		Ranking = other.Ranking;
		Name = other.Name;
		ShowName = other.ShowName;
		HeadId = other.HeadId;
		TowerLevel = other.TowerLevel;
		PassStar = other.PassStar;
		PassTime = other.PassTime;
		RoleIdList = new List<int>(other.RoleIdList);
		RoleLevelList = new List<int>(other.RoleLevelList);
		IsMyRank = other.IsMyRank;
		HasData = other.HasData;
		TitleId = other.TitleId;
		TitleStarLevel = other.TitleStarLevel;
		PlayerId = other.PlayerId;
		ShowRoleList = other.ShowRoleList;
	}
}
