public abstract class ModelBase
{
	public bool Init()
	{
		return OnInit();
	}

	public bool Clear()
	{
		return OnClear();
	}

	public bool LeaveLevel()
	{
		return OnLeaveLevel();
	}

	public bool ChangeMode()
	{
		return OnChangeMode();
	}

	protected virtual bool OnInit()
	{
		return true;
	}

	protected virtual bool OnClear()
	{
		return true;
	}

	protected virtual bool OnLeaveLevel()
	{
		return true;
	}

	protected virtual bool OnChangeMode()
	{
		return true;
	}
}
