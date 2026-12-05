public class RoleListData : MultiTemplateGridDataBase<BabelTowerRoleListItemData, BabelTowerRoleListItem>
{
	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override BabelTowerRoleListItem CreateProxy()
	{
		return new BabelTowerRoleListItem();
	}
}
