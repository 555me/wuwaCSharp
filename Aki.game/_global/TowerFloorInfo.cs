using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class TowerFloorInfo
{
	public readonly int Difficulties = -1;

	public readonly int Area = -1;

	public readonly int FloorNumber = -1;

	public readonly int Cost = -1;

	public readonly int TowerId;

	public int Star;

	public List<TowerRolePb> Formation;

	public List<int> StarIndex;

	public bool IsQuickPass;

	public TowerFloorInfo(int towerId, int star, List<TowerRolePb> formation, List<int> starIndex, bool isQuickPass)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		TowerId = towerId;
		Star = star;
		Formation = formation;
		StarIndex = starIndex;
		IsQuickPass = isQuickPass;
		Nullable towerInfo = TowerClimbConfig.Instance.GetTowerInfo(TowerId);
		TowerConfig value = towerInfo.Value;
		Difficulties = value.Difficulty;
		value = towerInfo.Value;
		Area = value.AreaNum;
		value = towerInfo.Value;
		FloorNumber = value.Floor;
		value = towerInfo.Value;
		Cost = value.Cost;
	}
}
