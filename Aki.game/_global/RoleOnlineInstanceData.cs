using Aki.Config;
using CSharpScript.Game.Module.RoleUi;

public class RoleOnlineInstanceData : RoleDataBase
{
	protected WeaponTrialData? WeaponTrialData;

	public RoleOnlineInstanceData(int id)
		: base(id)
	{
		SetDefaultData();
	}

	protected void SetDefaultData()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo roleConfig = GetRoleConfig();
		WeaponTrialData = new WeaponTrialData();
		WeaponTrialData.SetTrialId(roleConfig.WeaponType);
	}

	public override bool IsTrialRole()
	{
		return false;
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

	public override float GetShowAttributeValueById(int id)
	{
		return 0f;
	}

	public override bool IsOnlineRole()
	{
		return true;
	}

	public WeaponTrialData? GetWeaponData()
	{
		return WeaponTrialData;
	}

	public override int GetRoleCreateTime()
	{
		return 0;
	}

	public override bool GetIsNew()
	{
		return false;
	}
}
