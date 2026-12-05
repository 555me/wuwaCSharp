public class BuffItemUseLogic : ItemUseLogicBase
{
	public override bool IsMatch(int itemId)
	{
		return BuffItemConfig.Instance.IsBuffItem(itemId);
	}

	public override void OnUse(int itemId, int num)
	{
		ItemUseLogic.TryUseBuffItem(itemId, num);
	}
}
