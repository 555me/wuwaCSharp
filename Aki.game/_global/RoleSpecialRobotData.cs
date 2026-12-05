public class RoleSpecialRobotData : RoleRobotData
{
	protected bool IsUnlockInternal;

	protected bool IsVisibleInFormationInternal;

	protected bool IsVisibleInRoleSystemInternal;

	public RoleSpecialRobotData(int id)
		: base(id)
	{
		SetDefaultData();
	}

	public bool IsUnlock()
	{
		return IsUnlockInternal;
	}

	public void SetIsUnlock(bool value)
	{
		IsUnlockInternal = value;
	}

	public override bool CanEditInFormation()
	{
		return true;
	}

	public override bool IsVisibleInFormation()
	{
		return IsVisibleInFormationInternal;
	}

	public void SetIsVisibleInFormation(bool value)
	{
		IsVisibleInFormationInternal = value;
	}

	public bool IsVisibleInRoleSystem()
	{
		return IsVisibleInRoleSystemInternal;
	}

	public void SetIsVisibleInRoleSystem(bool value)
	{
		IsVisibleInRoleSystemInternal = value;
	}
}
