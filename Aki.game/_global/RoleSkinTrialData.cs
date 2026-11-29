using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class RoleSkinTrialData : ActivityBaseData
{
	public bool TrialState;

	private readonly List<RoleSkinTrailContentData> RoleSkinTrailContentDataList = new List<RoleSkinTrailContentData>();

	protected override void PhraseEx(ActivityData data)
	{
		RoleSkinTrailContentDataList.Clear();
		foreach (RoleSkinTrialTask item in data.RoleSkinTrialInfoActivity.RoleSkinTrialTask)
		{
			RoleSkinTrailContentData roleSkinTrailContentData = new RoleSkinTrailContentData();
			roleSkinTrailContentData.Phrase(item);
			RoleSkinTrailContentDataList.Add(roleSkinTrailContentData);
		}
	}

	public void FinishRewardById(int roleId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		RoleSkinTrailContentData roleSkinTrailContentDataById = GetRoleSkinTrailContentDataById(roleId);
		if (roleSkinTrailContentDataById != null)
		{
			roleSkinTrailContentDataById.ChallengeState = (ChallengeState)2;
		}
	}

	public RoleSkinTrailContentData? GetRoleSkinTrailContentDataByRoleId(int roleId)
	{
		return RoleSkinTrailContentDataList.Find((RoleSkinTrailContentData data) => data.RoleId == roleId);
	}

	public RoleSkinTrailContentData? GetRoleSkinTrailContentDataById(int id)
	{
		return RoleSkinTrailContentDataList.Find((RoleSkinTrailContentData data) => data.Id == id);
	}

	public RoleSkinTrialActivity GetConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return RoleSkinTrialConfig.Instance.GetRoleSkinTrialActivityByActivityId(Id).Value;
	}

	public int GetSelectIdByIndex(int index)
	{
		List<int> roleList = GetRoleList();
		if (roleList.Count <= index)
		{
			return 0;
		}
		return roleList[index];
	}

	public int? GetInstanceIdById(int id)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleSkinTrialInfoById = RoleSkinTrialConfig.Instance.GetRoleSkinTrialInfoById(id);
		if (!roleSkinTrialInfoById.HasValue)
		{
			return null;
		}
		RoleSkinTrialInfo valueOrDefault = roleSkinTrialInfoById.GetValueOrDefault();
		return valueOrDefault.InstanceId;
	}

	public List<int> GetRoleList()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkinTrialActivity config = GetConfig();
		return new List<int>(config.GetRoleIdListArray());
	}

	public ChallengeState GetRewardStateById(int id)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return (ChallengeState)(((Nullable)(GetRoleSkinTrailContentDataById(id)?.ChallengeState)) ?? 0);
	}

	public IItemGridData[]? GetRewardDataById(int id)
	{
		return GetRoleSkinTrailContentDataById(id)?.GetRewardData();
	}

	public Nullable GetInfoByRoleIdAndInstanceDungeonId(int roleId, int dungeonId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		foreach (RoleSkinTrailContentData roleSkinTrailContentData in RoleSkinTrailContentDataList)
		{
			if (roleSkinTrailContentData.RoleId == roleId)
			{
				RoleSkinTrialInfo roleSkinTrialInfo = roleSkinTrailContentData.GetRoleSkinTrialInfo();
				if (roleSkinTrialInfo.InstanceId == dungeonId)
				{
					return roleSkinTrialInfo;
				}
			}
		}
		return null;
	}

	public Nullable GetRoleSkinTrialUiConfigById(int id)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return GetRoleSkinTrailContentDataById(id)?.GetRoleSkinTrialUiConfig();
	}

	public int GetAccessIdById(int id)
	{
		return GetRoleSkinTrailContentDataById(id)?.GetAccessId() ?? 0;
	}

	public override bool NeedSelfControlFirstRedPoint()
	{
		return false;
	}

	public override bool GetExDataRedPointShowState()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		foreach (RoleSkinTrailContentData roleSkinTrailContentData in RoleSkinTrailContentDataList)
		{
			if ((int)roleSkinTrailContentData.ChallengeState == 1)
			{
				return true;
			}
		}
		return false;
	}

	protected override bool GetExDataFinishShowState()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		foreach (RoleSkinTrailContentData roleSkinTrailContentData in RoleSkinTrailContentDataList)
		{
			if ((int)roleSkinTrailContentData.ChallengeState != 2)
			{
				return false;
			}
		}
		return true;
	}
}
