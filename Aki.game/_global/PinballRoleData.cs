public class PinballRoleData : PinballRoleDataBase
{
	public PinballRoleData(int id)
		: base(id)
	{
	}

	public override bool IsLocked()
	{
		return false;
	}
}
