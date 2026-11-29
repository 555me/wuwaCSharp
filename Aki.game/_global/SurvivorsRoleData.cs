using System;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;

public class SurvivorsRoleData : RoleDataBase
{
	public int SurRoleId;

	public bool IsUnLock;

	public int TrialRoleId;

	public string IconPath;

	public int QualityId;

	public int InitWeaponID;

	public string DefaultEvolveTxtID;

	public int UnlockConditionId;

	public int PropId;

	public bool IsSurvivorsTrial;

	public SurvivorsRoleData(int surRoleId, int trialRoleId, bool isUnLock)
		: base(trialRoleId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		SurRoleId = surRoleId;
		TrialRoleId = trialRoleId;
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(TrialRoleId).Value;
		Id = value.Id;
		IconPath = value.RoleHeadIconBig;
		QualityId = value.QualityId;
		IsUnLock = isUnLock;
		SurvivorsRoleEvolve value2 = SurvivorsRogueConfig.Instance.GetSurvivorsRoleDefaultEvolve(SurRoleId).Value;
		DefaultEvolveTxtID = value2.Describe;
		SurvivorsRole value3 = SurvivorsRogueConfig.Instance.GetSurvivorsRole(SurRoleId).Value;
		UnlockConditionId = value3.UnlockConditionId;
		InitWeaponID = value3.InitWeapon;
		PropId = value3.PropId;
	}

	public override bool IsTrialRole()
	{
		return true;
	}

	public override int GetRoleId()
	{
		return Id;
	}

	public override string GetName(int? playerId = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo roleConfig = GetRoleConfig();
		return RoleConfig.Instance.GetRoleName(roleConfig.Name);
	}

	public override bool CanChangeName()
	{
		return false;
	}

	public override bool IsOnlineRole()
	{
		return false;
	}

	public override int GetRoleCreateTime()
	{
		return 0;
	}

	public override bool GetIsNew()
	{
		return false;
	}

	public Nullable GetSurRoleConfig()
	{
		return SurvivorsRogueConfig.Instance.GetSurvivorsRole(SurRoleId);
	}
}
