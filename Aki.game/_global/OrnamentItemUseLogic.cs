public class OrnamentItemUseLogic : ItemUseLogicBase
{
	public override bool CheckUseCondition(int itemId, int num)
	{
		return RoleOrnamentModel.Instance.IsOwnOrnament(itemId);
	}

	public override void OnUse(int itemId, int num)
	{
		RoleController.Instance.SkipToRoleOrnamentViewByItemId(itemId);
	}
}
