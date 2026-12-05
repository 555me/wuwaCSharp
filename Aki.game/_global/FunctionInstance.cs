public class FunctionInstance
{
	private readonly EFunctionType FunctionType;

	private int Flag;

	private bool IsLockByBehaviorTree;

	public FunctionInstance(int flag, EFunctionType functionId)
	{
		Flag = flag;
		FunctionType = functionId;
		IsLockByBehaviorTree = false;
	}

	public int GetFunctionId()
	{
		return (int)FunctionType;
	}

	public bool GetIsShow()
	{
		return (Flag & 1) > 0;
	}

	public bool GetIsOpen()
	{
		return (Flag & 2) > 0;
	}

	public bool GetHasManualShowUi()
	{
		return (Flag & 4) > 0;
	}

	public void SetFlag(int value)
	{
		Flag = value;
	}

	public void SetIsLockByBehaviorTree(bool value)
	{
		IsLockByBehaviorTree = value;
	}

	public bool GetIsLockByBehaviorTree()
	{
		return IsLockByBehaviorTree;
	}
}
