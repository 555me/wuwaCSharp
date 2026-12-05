public abstract class ConfigBase
{
	public bool Init()
	{
		return OnInit();
	}

	public bool Clear()
	{
		return OnClear();
	}

	protected virtual bool OnInit()
	{
		return true;
	}

	protected virtual bool OnClear()
	{
		return true;
	}
}
