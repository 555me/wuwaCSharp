using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class ActivityTowerGuideData : ActivityBaseData
{
	public int[] TowerDifficultIdList = new int[2] { 1, 2 };

	private readonly Dictionary<int, ETowerProgressState> TowerRewardMap = new Dictionary<int, ETowerProgressState>();

	private readonly Dictionary<int, bool> TowerRewardClaimed = new Dictionary<int, bool>();

	public int TrialRoleId;

	public int MapMarkId;

	protected override void PhraseEx(ActivityData data)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		ActivityTowerGuideController.Instance.SetCurrentActivityId(Id);
		for (int i = 0; i < TowerDifficultIdList.Length; i++)
		{
			SetRewardClaimed(TowerDifficultIdList[i], isClaimed: false);
		}
		ActivityTowerGuideController.Instance.RequestTowerRewardInfo();
		Nullable towerGuideById = ActivityTowerGuideConfig.Instance.GetTowerGuideById(1);
		if (towerGuideById.HasValue)
		{
			TowerGuide value = towerGuideById.Value;
			TrialRoleId = value.TrialRoleId;
			value = towerGuideById.Value;
			MapMarkId = value.MapMark;
		}
	}

	public override bool GetExDataRedPointShowState()
	{
		for (int i = 0; i < TowerDifficultIdList.Length; i++)
		{
			if (GetTowerProgressState(TowerDifficultIdList[i]) == ETowerProgressState.FinishedAndUnClaimed)
			{
				return true;
			}
		}
		return false;
	}

	protected override bool GetExDataFinishShowState()
	{
		for (int i = 0; i < TowerDifficultIdList.Length; i++)
		{
			if (GetTowerProgressState(TowerDifficultIdList[i]) != ETowerProgressState.FinishedAndClaimed)
			{
				return false;
			}
		}
		return true;
	}

	public ETowerGuideViewState GetViewState()
	{
		if (!IsUnLock())
		{
			return ETowerGuideViewState.InActive;
		}
		bool flag = true;
		for (int i = 0; i < TowerDifficultIdList.Length; i++)
		{
			if (GetTowerProgressState(TowerDifficultIdList[i]) != ETowerProgressState.FinishedAndClaimed)
			{
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			return ETowerGuideViewState.Active;
		}
		return ETowerGuideViewState.Finished;
	}

	public void SetRewardClaimed(int id, bool isClaimed)
	{
		TowerRewardClaimed[id] = isClaimed;
		RefreshRewardState((ETowerDifficultId)id);
	}

	public void RefreshRewardState(ETowerDifficultId id)
	{
		ETowerProgressState rewardState = GetRewardState(id);
		TowerRewardMap[(int)id] = rewardState;
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	private ETowerProgressState GetRewardState(ETowerDifficultId id)
	{
		if (!IsUnLock())
		{
			return ETowerProgressState.InActive;
		}
		if (!TowerModel.Instance.GetDifficultyIsClear((int)id))
		{
			return ETowerProgressState.Active;
		}
		if (TowerRewardClaimed.TryGetValue((int)id, out var value) & value)
		{
			return ETowerProgressState.FinishedAndClaimed;
		}
		return ETowerProgressState.FinishedAndUnClaimed;
	}

	public (int, int) GetTowerProgress(ETowerDifficultId id)
	{
		return TowerModel.Instance.GetDifficultyProgress((int)id);
	}

	public ETowerProgressState GetTowerProgressState(int id)
	{
		if (!TowerRewardMap.TryGetValue(id, out var value))
		{
			return ETowerProgressState.InActive;
		}
		return value;
	}

	public RoleDataBase? GetTrialRoleData()
	{
		return RoleModel.Instance.GetRoleDataById(TrialRoleId);
	}
}
