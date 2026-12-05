public class SpecialItemLogicBase
{
	protected int ConfigId;

	public SpecialItemLogicBase(int configId)
	{
		ConfigId = configId;
	}

	public virtual void Init()
	{
	}

	public virtual void Destroy()
	{
	}

	public virtual bool CheckUseCondition()
	{
		return true;
	}

	public virtual void OnUse()
	{
	}
}
