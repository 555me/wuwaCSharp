using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class EditTeamData
{
	protected List<CharacterData> CharacterDataList = new List<CharacterData>();

	private int LevelInternal = 1;

	public bool IsOwn;

	public int Level => LevelInternal;

	public string? Name
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			PlayerInfoModel instance = PlayerInfoModel.Instance;
			EntrustRole entrustRoleById = BusinessConfig.Instance.GetEntrustRoleById(Id);
			if ((entrustRoleById.Type == 1 && instance.GetPlayerGender() == EPlayerGender.Male) || (entrustRoleById.Type == 2 && instance.GetPlayerGender() == EPlayerGender.Female))
			{
				return instance.GetAccountName();
			}
			return ConfigMultiTextLang.GetLocalTextNew(entrustRoleById.Name, (string)null);
		}
	}

	public int Id { get; }

	public int Type { get; }

	public int UnLockCondition { get; }

	public EditTeamData(int id, int type, int unLockCondition)
	{
		Id = id;
		Type = type;
		UnLockCondition = unLockCondition;
		for (int i = 1; i <= 3; i++)
		{
			CharacterDataList.Add(new CharacterData(i));
		}
	}

	public List<CharacterData> GetCharacterDataList()
	{
		return CharacterDataList;
	}

	public void SetCharacterDataList(RoleProperSettle data)
	{
		CharacterDataList[0].SetCurrentValue(data.PropertyA);
		CharacterDataList[1].SetCurrentValue(data.PropertyB);
		CharacterDataList[2].SetCurrentValue(data.PropertyC);
		LevelInternal = data.Level;
	}

	public void SetCharacterDataByEditTeamData(EditTeamData editTeamData)
	{
		CharacterDataList[0].SetCurrentValue(editTeamData.CharacterDataList[0].CurrentValue);
		CharacterDataList[1].SetCurrentValue(editTeamData.CharacterDataList[1].CurrentValue);
		CharacterDataList[2].SetCurrentValue(editTeamData.CharacterDataList[2].CurrentValue);
		LevelInternal = editTeamData.Level;
	}

	public int GetAllCharacterValue()
	{
		int num = 0;
		foreach (CharacterData characterData in CharacterDataList)
		{
			num += characterData.CurrentValue;
		}
		return num;
	}

	public EEditTeamDataUnLockState GetTeamDataUnLockState()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (IsOwn)
		{
			return EEditTeamDataUnLockState.UnLock;
		}
		EntrustRole entrustRoleById = BusinessConfig.Instance.GetEntrustRoleById(Id);
		if (entrustRoleById.JumpType == 1)
		{
			if ((int)MoonChasingTaskModel.Instance.GetMainLineState(entrustRoleById.JumpParam) != 0)
			{
				return EEditTeamDataUnLockState.TaskUnFinish;
			}
		}
		else if (entrustRoleById.JumpType == 2 && (int)MoonChasingTaskModel.Instance.GetBranchLineState(entrustRoleById.JumpParam) != 0)
		{
			return EEditTeamDataUnLockState.TaskUnFinish;
		}
		return EEditTeamDataUnLockState.BuildingUnlock;
	}

	public string GetUnLockConditionDesc()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		switch (GetTeamDataUnLockState())
		{
		case EEditTeamDataUnLockState.UnLock:
			return "";
		case EEditTeamDataUnLockState.BuildingUnlock:
		{
			EntrustRole entrustRoleById = BusinessConfig.Instance.GetEntrustRoleById(Id);
			if (entrustRoleById.JumpType == 2)
			{
				int buildingIdByRoleId = MoonChasingBuildingModel.Instance.GetBuildingIdByRoleId(Id);
				if (buildingIdByRoleId <= 0)
				{
					return ConfigMultiTextLang.GetLocalTextNew("Moonfiesta_InviteCondition2", (string)null);
				}
				BuildingData buildingDataById = MoonChasingBuildingModel.Instance.GetBuildingDataById(buildingIdByRoleId);
				return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Moonfiesta_InviteCondition1", (string)null), new string[1] { buildingDataById.GetBuildingName() });
			}
			break;
		}
		}
		return ConfigMultiTextLang.GetLocalTextNew(LevelGeneralCommons.GetConditionGroupHintText(UnLockCondition), (string)null);
	}
}
