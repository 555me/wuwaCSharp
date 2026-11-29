using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.RoleUi;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightRankData
{
	private const int HIGHEST_QUALITY = 5;

	private const int LOWEST_QUALITY = 3;

	public string Name = "";

	public bool HasData;

	public int Score;

	public string TexturePath = "";

	public int KillNum;

	public int WaveNum;

	public int BuffGateNum;

	public int DisplayThreshold;

	public Dictionary<int, Dictionary<int, int>> ItemNumMap = new Dictionary<int, Dictionary<int, int>>();

	public List<MotorFightItemData> ItemList = new List<MotorFightItemData>();

	public bool IsMyRank { get; set; }

	public MotorFightRankData(bool isMyRank = false)
	{
		IsMyRank = isMyRank;
	}

	public void SetDataByConfig(MotorFightRank data)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = GetRoleConfig(data.RoleId);
		RoleInfo value = roleConfig.Value;
		Name = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
		value = roleConfig.Value;
		TexturePath = value.FormationRoleCard;
		Score = data.Score;
		WaveNum = data.WaveNum;
		KillNum = data.KillNum;
		DisplayThreshold = data.DisplayThreshold;
		BuffGateNum = data.BuffGateNum;
		foreach (DicIntInt item2 in data.CollectionItemIter())
		{
			DicIntInt current = item2;
			int key = current.Key;
			int value2 = current.Value;
			MotorFightItem value3 = MotorFightConfig.Instance.GetMotorFightItemConfig(key).Value;
			MotorFightItemData item = new MotorFightItemData(value3, value2);
			ItemList.Add(item);
			if (!ItemNumMap.ContainsKey(value3.Type))
			{
				ItemNumMap[value3.Type] = new Dictionary<int, int>();
			}
			Dictionary<int, int> dictionary = ItemNumMap[value3.Type];
			if (!dictionary.ContainsKey(value3.Quality))
			{
				dictionary[value3.Quality] = 0;
			}
			dictionary[value3.Quality] = (dictionary.ContainsKey(value3.Quality) ? dictionary[value3.Quality] : 0) + value2;
			ItemNumMap[value3.Type] = dictionary;
		}
		ItemList.Sort(SortItemList);
		HasData = true;
	}

	public void SetDataByServerInfo(MotorFightPlayerRankingInfo? data)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		TrialRoleInfo value;
		RoleInfo value2;
		if (data == null || data.ResultCommon.TotalScore == 0)
		{
			Name = FunctionModel.Instance.GetPlayerName();
			int trialRoleId = MotorFightController.Instance.GetMotorFightActivityData().GetMotorFightRoleList()[0].TrialRoleId;
			Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(trialRoleId);
			value = trialRoleConfig.Value;
			Nullable roleConfig = GetRoleConfig(value.ParentId);
			value2 = roleConfig.Value;
			TexturePath = value2.FormationRoleCard;
			return;
		}
		Name = data.Name;
		Score = data.ResultCommon.TotalScore;
		KillNum = data.ResultCommon.KillMonsterCount;
		WaveNum = data.ResultCommon.PassedWaveNum;
		BuffGateNum = data.ResultCommon.SelectedBuffGateCount;
		ItemList = new List<MotorFightItemData>();
		foreach (MotorFightCollectItemInfo item2 in data.ResultCommon.Items)
		{
			MotorFightItem value3 = MotorFightConfig.Instance.GetMotorFightItemConfig(item2.ItemId).Value;
			MotorFightItemData item = new MotorFightItemData(value3, item2.Count);
			ItemList.Add(item);
			if (!ItemNumMap.ContainsKey(value3.Type))
			{
				ItemNumMap[value3.Type] = new Dictionary<int, int>();
			}
			Dictionary<int, int> dictionary = ItemNumMap[value3.Type];
			if (!dictionary.ContainsKey(value3.Quality))
			{
				dictionary[value3.Quality] = 0;
			}
			dictionary[value3.Quality] = (dictionary.ContainsKey(value3.Quality) ? dictionary[value3.Quality] : 0) + item2.Count;
			ItemNumMap[value3.Type] = dictionary;
		}
		ItemList.Sort(SortItemList);
		Nullable motorFightRoleConfig = MotorFightConfig.Instance.GetMotorFightRoleConfig(data.ResultCommon.RoleId);
		if (motorFightRoleConfig.HasValue)
		{
			RoleConfig instance = RoleConfig.Instance;
			MotorFightRole value4 = motorFightRoleConfig.Value;
			Nullable trialRoleConfig2 = instance.GetTrialRoleConfig(value4.TrialRole);
			value = trialRoleConfig2.Value;
			Nullable roleConfig2 = GetRoleConfig(value.ParentId);
			value2 = roleConfig2.Value;
			TexturePath = value2.FormationRoleCard;
			HasData = true;
		}
	}

	private Nullable GetRoleConfig(int roleId)
	{
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		if (!roleConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)72, "摩托战斗排行榜角色数据异常", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
			return null;
		}
		return roleConfig;
	}

	private int SortItemList(MotorFightItemData a, MotorFightItemData b)
	{
		if (a.Type != b.Type)
		{
			Dictionary<int, int> dictionary = ItemNumMap[a.Type];
			Dictionary<int, int> dictionary2 = ItemNumMap[b.Type];
			if (dictionary.Count != dictionary2.Count)
			{
				return dictionary2.Count - dictionary.Count;
			}
			for (int num = 5; num >= 3; num--)
			{
				int num2 = (dictionary.ContainsKey(num) ? dictionary[num] : 0);
				int num3 = (dictionary2.ContainsKey(num) ? dictionary2[num] : 0);
				if (num2 != num3)
				{
					return num3 - num2;
				}
			}
			return a.Type - b.Type;
		}
		if (a.Quality != b.Quality)
		{
			return b.Quality - a.Quality;
		}
		return a.Id - b.Id;
	}
}
