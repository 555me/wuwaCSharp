public class PinballLockedRoleData : PinballRoleDataBase
{
	public PinballLockedRoleData(int id)
		: base(id)
	{
	}

	public override bool IsLocked()
	{
		return true;
	}
}
