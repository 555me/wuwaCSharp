using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class PinballRankData
{
	public int Ranking;

	public string Name = "";

	public int TowerLevel;

	public int CostTime;

	public bool HasData;

	public int DisplayThreshold;

	public List<(int RoleId, int Level)> Formation = new List<(int, int)>();

	public bool IsMyRank;

	public PinballRankData(bool isMyRank)
	{
		IsMyRank = isMyRank;
	}

	public static bool IsValidServerRankData(PinballRankData? data)
	{
		if (data == null)
		{
			return false;
		}
		return data.TowerLevel > 0;
	}

	public void SetDataByConfig(int towerLevel)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballRankConfigByTower = PinballConfig.Instance.GetPinballRankConfigByTower(towerLevel);
		if (!pinballRankConfigByTower.HasValue)
		{
			return;
		}
		PinballRank value = pinballRankConfigByTower.Value;
		TowerLevel = value.Tower;
		value = pinballRankConfigByTower.Value;
		CostTime = value.PassTime;
		value = pinballRankConfigByTower.Value;
		DisplayThreshold = value.DisplayThreshold;
		value = pinballRankConfigByTower.Value;
		string text = ConfigMultiTextLang.GetLocalTextNew(value.PlayerName, (string)null);
		if (text == null)
		{
			value = pinballRankConfigByTower.Value;
			text = value.PlayerName ?? "";
		}
		Name = text;
		Formation = new List<(int, int)>();
		value = pinballRankConfigByTower.Value;
		int roleListLength = value.RoleListLength;
		for (int i = 0; i < roleListLength; i++)
		{
			value = pinballRankConfigByTower.Value;
			string text2 = value.RoleList(i);
			if (text2 != null)
			{
				string[] array = text2.Split(':');
				if (array.Length >= 2)
				{
					Formation.Add((int.TryParse(array[0], out var result) ? result : 0, int.TryParse(array[1], out var result2) ? result2 : 0));
				}
			}
		}
		HasData = true;
	}

	public void SetDataByServerInfo(PinballRankData? data)
	{
		if (!IsValidServerRankData(data))
		{
			return;
		}
		Name = data.Name;
		TowerLevel = data.TowerLevel;
		CostTime = data.CostTime;
		Formation = new List<(int, int)>();
		foreach (PinballRoleData item in data.Formation)
		{
			Formation.Add((item.ConfigId, item.RoleLevel));
		}
		HasData = true;
	}

	public void SetMyRankData(PinballRankData? data)
	{
		if (!IsValidServerRankData(data))
		{
			Name = FunctionModel.Instance.GetPlayerName();
			TowerLevel = 0;
			CostTime = 0;
			Formation = new List<(int, int)>();
			HasData = false;
		}
		else
		{
			SetDataByServerInfo(data);
		}
	}
}
