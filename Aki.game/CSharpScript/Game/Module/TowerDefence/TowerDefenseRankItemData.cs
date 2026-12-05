using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseRankItemData
{
	public const string FIRSTPLAYER_COLOR = "CB9C38FF";

	public const string SECONDPLAYER_COLOR = "6A7E9DFF";

	public const string THIRDPLAYER_COLOR = "997E76FF";

	public const string FIRST_RANKBG = "T_TipItemBgGold";

	public const string SECOND_RANKBG = "T_TipItemBgSilver";

	public const string THIRD_RANKBG = "T_TipItemBgCopper";

	public const string OTHER_RANKBG = "T_TipItemBgMask";

	public const int MAX_COUNT = 3;

	public readonly bool IsSelfInData;

	public TowerDefencePassInfo ServerData;

	public bool IsOnline;

	public bool IsDifficult;

	public bool IsInRank = true;

	public bool IsSelf;

	public int Rank;

	public readonly List<TowerDefenseRankRoleData> RoleDataList = new List<TowerDefenseRankRoleData>();

	private readonly Dictionary<int, string> PlayerNameMap = new Dictionary<int, string>();

	public bool IsEmpty => ServerData.PlayerPassInfo.Count == 0;

	public int PassScore
	{
		get
		{
			if (IsDifficult)
			{
				return ServerData.PassTime;
			}
			return ServerData.Score;
		}
	}

	public int PassTime => ServerData.PassTime;

	public string TopThreeNumColor
	{
		get
		{
			if (IsFirst)
			{
				return "CB9C38FF";
			}
			if (IsSecond)
			{
				return "6A7E9DFF";
			}
			if (IsThird)
			{
				return "997E76FF";
			}
			return "FFFFFFFF";
		}
	}

	public string RankBg
	{
		get
		{
			if (IsFirst)
			{
				return "T_TipItemBgGold";
			}
			if (IsSecond)
			{
				return "T_TipItemBgSilver";
			}
			if (IsThird)
			{
				return "T_TipItemBgCopper";
			}
			return "T_TipItemBgMask";
		}
	}

	public bool IsFirst
	{
		get
		{
			if (Rank == 1)
			{
				return IsInRank;
			}
			return false;
		}
	}

	public bool IsSecond
	{
		get
		{
			if (Rank == 2)
			{
				return IsInRank;
			}
			return false;
		}
	}

	public bool IsThird
	{
		get
		{
			if (Rank == 3)
			{
				return IsInRank;
			}
			return false;
		}
	}

	public bool IsTopThree
	{
		get
		{
			if (!IsFirst && !IsSecond)
			{
				return IsThird;
			}
			return true;
		}
	}

	public TowerDefenseRankItemData(bool isOnline, bool isDifficult, TowerDefencePassInfo data)
	{
		IsOnline = isOnline;
		IsDifficult = isDifficult;
		ServerData = data;
		InitRoleDataList();
		InitPlayerNameList();
		IsSelfInData = GetIsInSelfData();
	}

	private void InitRoleDataList()
	{
		if (IsOnline)
		{
			int i = 0;
			for (int count = ServerData.PlayerPassInfo.Count; i < count; i++)
			{
				foreach (TowerDefenceRolePassInfo role in ServerData.PlayerPassInfo[i].RoleList)
				{
					TowerDefenseRankRoleData towerDefenseRankRoleData = new TowerDefenseRankRoleData();
					towerDefenseRankRoleData.RoleSkinId = role.RoleSkinId;
					towerDefenseRankRoleData.RoleLevel = role.RoleLevel;
					towerDefenseRankRoleData.PhantomId = role.PhantomId;
					towerDefenseRankRoleData.IsOnline = true;
					towerDefenseRankRoleData.IsEmpty = false;
					towerDefenseRankRoleData.Pos = i;
					RoleDataList.Add(towerDefenseRankRoleData);
				}
			}
			for (int j = RoleDataList.Count; j < 3; j++)
			{
				TowerDefenseRankRoleData item = new TowerDefenseRankRoleData();
				RoleDataList.Add(item);
			}
		}
		else
		{
			if (ServerData.PlayerPassInfo.Count <= 0)
			{
				return;
			}
			foreach (TowerDefenceRolePassInfo role2 in ServerData.PlayerPassInfo[0].RoleList)
			{
				TowerDefenseRankRoleData towerDefenseRankRoleData2 = new TowerDefenseRankRoleData();
				towerDefenseRankRoleData2.RoleSkinId = role2.RoleSkinId;
				towerDefenseRankRoleData2.RoleLevel = role2.RoleLevel;
				towerDefenseRankRoleData2.PhantomId = role2.PhantomId;
				towerDefenseRankRoleData2.IsOnline = false;
				towerDefenseRankRoleData2.IsEmpty = false;
				RoleDataList.Add(towerDefenseRankRoleData2);
			}
			for (int k = RoleDataList.Count; k < 3; k++)
			{
				TowerDefenseRankRoleData item2 = new TowerDefenseRankRoleData();
				RoleDataList.Add(item2);
			}
		}
	}

	private void InitPlayerNameList()
	{
		foreach (TowerDefencePassPlayerInfo item in ServerData.PlayerPassInfo)
		{
			PlayerNameMap[item.PlayerId] = item.Name;
		}
	}

	private bool GetIsInSelfData()
	{
		int? id = PlayerInfoModel.Instance.GetId();
		foreach (TowerDefencePassPlayerInfo item in ServerData.PlayerPassInfo)
		{
			if (item.PlayerId == id)
			{
				return true;
			}
		}
		return false;
	}

	public List<ITowerDefenseRankPlayerName> GetPlayerNameList()
	{
		List<ITowerDefenseRankPlayerName> list = new List<ITowerDefenseRankPlayerName>();
		foreach (TowerDefencePassPlayerInfo item in ServerData.PlayerPassInfo)
		{
			string playerName = PlayerNameMap[item.PlayerId];
			list.Add(new TowerDefenseRankPlayerName
			{
				PlayerId = item.PlayerId,
				PlayerName = playerName
			});
		}
		return list;
	}

	public void RefreshPlayerName(bool isIsOpenAnonymousName)
	{
		int value = PlayerInfoModel.Instance.GetId().Value;
		if (PlayerNameMap.ContainsKey(value))
		{
			string value2 = (isIsOpenAnonymousName ? "" : PlayerInfoModel.Instance.GetAccountName());
			PlayerNameMap[value] = value2;
		}
	}
}
