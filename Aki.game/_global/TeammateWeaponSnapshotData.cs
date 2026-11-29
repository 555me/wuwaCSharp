public class TeammateWeaponSnapshotData : WeaponDataBase
{
	private readonly int ItemId;

	private readonly int BreachLevel;

	private int RoleId;

	public TeammateWeaponSnapshotData(int itemId, int breachLevel)
	{
		ItemId = itemId;
		BreachLevel = breachLevel;
	}

	public override int GetItemId()
	{
		return ItemId;
	}

	public override int GetBreachLevel()
	{
		return BreachLevel;
	}

	public override int GetLevel()
	{
		return 1;
	}

	public override int GetResonanceLevel()
	{
		return 1;
	}

	public override bool IsTrial()
	{
		return false;
	}

	public override bool HasRole()
	{
		return RoleId != 0;
	}

	public override void SetRoleId(int roleId)
	{
		RoleId = roleId;
	}

	public override int GetRoleId()
	{
		return RoleId;
	}
}
