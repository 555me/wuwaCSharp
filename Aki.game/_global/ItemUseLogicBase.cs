public abstract class ItemUseLogicBase
{
	public virtual bool IsMatch(int itemId)
	{
		return false;
	}

	public virtual bool CheckUseCondition(int itemId, int num)
	{
		return true;
	}

	public abstract void OnUse(int itemId, int num);
}
