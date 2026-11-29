public class RoleGroupTitleData : MultiTemplateGridDataBase<RoleGroupTitleData_Data, RoleGroupTitleItem>
{
	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override RoleGroupTitleItem CreateProxy()
	{
		return new RoleGroupTitleItem();
	}
}
