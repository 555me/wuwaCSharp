public class EditFormationRoleFilter : RoleFilter
{
	public override TDefaultFilter[] DefaultFilterList()
	{
		return new TDefaultFilter[1] { IsEditFormation };
	}

	private bool IsEditFormation(object data)
	{
		int dataId = ((RoleDataBase)data).GetDataId();
		return RoleSelectModel.Instance.GetRoleIndex(dataId) > 0;
	}
}
