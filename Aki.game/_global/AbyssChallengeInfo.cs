using System;
using System.Collections.Generic;
using Aki.Protocol;

public class AbyssChallengeInfo
{
	public bool IsSelf;

	public bool IsSelfInData;

	public bool IsInRank = true;

	private readonly Dictionary<int, string> PlayerNameMap = new Dictionary<int, string>();

	private AbyssChallengePassPlayerInfo[] PlayerInfoList = Array.Empty<AbyssChallengePassPlayerInfo>();

	private int PassTime;

	private int ChallengeId;

	private bool IsSingle;

	private bool ShowName;

	private int OwnerId;

	private int PassWave;

	public int Rank;

	private DangoAbyssRankRoleData[] RankRoleDataList = Array.Empty<DangoAbyssRankRoleData>();

	public bool IsEmpty => PlayerInfoList.Length == 0;

	public string RankBg
	{
		get
		{
			if (IsFirst)
			{
				return "T_AnniversaryCelebrationRankBg_1";
			}
			if (IsSecond)
			{
				return "T_AnniversaryCelebrationRankBg_2";
			}
			if (IsThird)
			{
				return "T_AnniversaryCelebrationRankBg_3";
			}
			return "T_AnniversaryCelebrationRankBgOther";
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

	public void RefreshPlayerName(bool mode)
	{
		int value = PlayerInfoModel.Instance.GetId().Value;
		if (PlayerNameMap.ContainsKey(value))
		{
			string value2 = ((!mode) ? "" : PlayerInfoModel.Instance.GetAccountName());
			PlayerNameMap[value] = value2;
		}
	}

	public DangoAbyssRankRoleData[] GetDangoAbyssRankRoleData()
	{
		if (RankRoleDataList.Length == 0)
		{
			List<DangoAbyssRankRoleData> list = new List<DangoAbyssRankRoleData>();
			if (!GetIsSingle())
			{
				int i = 0;
				for (int num = PlayerInfoList.Length; i < num; i++)
				{
					AbyssChallengePassRoleInfo[] passRoleInfoList = PlayerInfoList[i].GetPassRoleInfoList();
					foreach (AbyssChallengePassRoleInfo abyssChallengePassRoleInfo in passRoleInfoList)
					{
						DangoAbyssRankRoleData dangoAbyssRankRoleData = new DangoAbyssRankRoleData();
						dangoAbyssRankRoleData.RoleSkinId = abyssChallengePassRoleInfo.GetRoleSkinId();
						dangoAbyssRankRoleData.RoleLevel = abyssChallengePassRoleInfo.GetRoleLevel();
						dangoAbyssRankRoleData.DangoId = abyssChallengePassRoleInfo.GetDangoId();
						dangoAbyssRankRoleData.DangoEquipIds = abyssChallengePassRoleInfo.GetEquipmentList();
						dangoAbyssRankRoleData.IsOnline = true;
						dangoAbyssRankRoleData.IsEmpty = false;
						dangoAbyssRankRoleData.Pos = i;
						list.Add(dangoAbyssRankRoleData);
					}
				}
				for (int k = list.Count; k < 3; k++)
				{
					DangoAbyssRankRoleData item = new DangoAbyssRankRoleData();
					list.Add(item);
				}
			}
			else if (PlayerInfoList.Length != 0)
			{
				AbyssChallengePassRoleInfo[] passRoleInfoList = PlayerInfoList[0].GetPassRoleInfoList();
				foreach (AbyssChallengePassRoleInfo abyssChallengePassRoleInfo2 in passRoleInfoList)
				{
					DangoAbyssRankRoleData dangoAbyssRankRoleData2 = new DangoAbyssRankRoleData();
					dangoAbyssRankRoleData2.RoleSkinId = abyssChallengePassRoleInfo2.GetRoleSkinId();
					dangoAbyssRankRoleData2.RoleLevel = abyssChallengePassRoleInfo2.GetRoleLevel();
					dangoAbyssRankRoleData2.DangoId = abyssChallengePassRoleInfo2.GetDangoId();
					dangoAbyssRankRoleData2.DangoEquipIds = abyssChallengePassRoleInfo2.GetEquipmentList();
					dangoAbyssRankRoleData2.IsOnline = false;
					dangoAbyssRankRoleData2.IsEmpty = false;
					list.Add(dangoAbyssRankRoleData2);
				}
				for (int l = list.Count; l < 3; l++)
				{
					DangoAbyssRankRoleData item2 = new DangoAbyssRankRoleData();
					list.Add(item2);
				}
			}
			RankRoleDataList = list.ToArray();
		}
		return RankRoleDataList;
	}

	public AbyssChallengePassPlayerInfo[] GetPlayerInfoList()
	{
		return PlayerInfoList;
	}

	public int GetPassTime()
	{
		return PassTime;
	}

	public int GetProgress()
	{
		return PassWave;
	}

	public int GetChallengeId()
	{
		return ChallengeId;
	}

	public bool GetIsSingle()
	{
		return IsSingle;
	}

	public bool GetShowName()
	{
		return ShowName;
	}

	public int GetOwnerId()
	{
		return OwnerId;
	}

	public void SetNameMode(bool mode)
	{
		ShowName = mode;
	}

	public void Phrase(AbyssChallengeInfo data)
	{
		PlayerInfoList = Array.Empty<AbyssChallengePassPlayerInfo>();
		RankRoleDataList = Array.Empty<DangoAbyssRankRoleData>();
		List<AbyssChallengePassPlayerInfo> list = new List<AbyssChallengePassPlayerInfo>();
		int count = data.PlayerInfos.Count;
		int? id = PlayerInfoModel.Instance.GetId();
		PlayerNameMap.Clear();
		for (int i = 0; i < count; i++)
		{
			AbyssChallengePassPlayerInfo abyssChallengePassPlayerInfo = new AbyssChallengePassPlayerInfo();
			abyssChallengePassPlayerInfo.Phrase(data.PlayerInfos[i]);
			list.Add(abyssChallengePassPlayerInfo);
			PlayerNameMap[abyssChallengePassPlayerInfo.GetPlayerId()] = abyssChallengePassPlayerInfo.GetName();
			if (id == abyssChallengePassPlayerInfo.GetPlayerId())
			{
				IsSelfInData = true;
			}
		}
		PlayerInfoList = list.ToArray();
		PassTime = data.PassTime;
		ChallengeId = data.ChallengeId;
		IsSingle = data.IsSingle;
		ShowName = data.ShowName;
		OwnerId = data.OwnerId;
		PassWave = data.PassWave;
	}

	public Dictionary<int, string> GetPlayerNameMap()
	{
		return PlayerNameMap;
	}
}
