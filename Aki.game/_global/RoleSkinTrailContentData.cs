using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Reward;

public class RoleSkinTrailContentData
{
	public int RoleId;

	public int Id;

	public ChallengeState ChallengeState;

	public IItemGridData[] GetRewardData()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between Unknown and I4
		Nullable roleSkinTrialInfoByRoleId = RoleSkinTrialConfig.Instance.GetRoleSkinTrialInfoByRoleId(RoleId);
		if (roleSkinTrialInfoByRoleId.HasValue)
		{
			RoleSkinTrialInfo value = roleSkinTrialInfoByRoleId.Value;
			if (value.DropId != 0)
			{
				List<IItemGridData> list = new List<IItemGridData>();
				RewardConfig instance = RewardConfig.Instance;
				value = roleSkinTrialInfoByRoleId.Value;
				foreach (TItem dropPackagePreviewItem in instance.GetDropPackagePreviewItemList(value.DropId))
				{
					ItemGridData item = new ItemGridData
					{
						Item = dropPackagePreviewItem,
						HasClaimed = ((int)ChallengeState == 2)
					};
					list.Add(item);
				}
				return list.ToArray();
			}
		}
		return null;
	}

	public RoleSkinTrialInfo GetRoleSkinTrialInfo()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return RoleSkinTrialConfig.Instance.GetRoleSkinTrialInfoByRoleId(RoleId).Value;
	}

	public int GetInstanceDungeonId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkinTrialInfo roleSkinTrialInfo = GetRoleSkinTrialInfo();
		return roleSkinTrialInfo.InstanceId;
	}

	public int GetAccessId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkinTrialInfo roleSkinTrialInfo = GetRoleSkinTrialInfo();
		return roleSkinTrialInfo.AccessId;
	}

	public RoleSkinTrialUiConfig GetRoleSkinTrialUiConfig()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		RoleSkinTrialConfig instance = RoleSkinTrialConfig.Instance;
		RoleSkinTrialInfo roleSkinTrialInfo = GetRoleSkinTrialInfo();
		return instance.GetRoleSkinTrialUiConfigById(roleSkinTrialInfo.UiConfigId).Value;
	}

	public void Phrase(RoleSkinTrialTask data)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		Id = data.RoleSkinTrialInfoId;
		RoleSkinTrialInfo value = RoleSkinTrialConfig.Instance.GetRoleSkinTrialInfoById(Id).Value;
		RoleId = value.RoleId;
		ChallengeState = data.ChallengeState;
	}
}
