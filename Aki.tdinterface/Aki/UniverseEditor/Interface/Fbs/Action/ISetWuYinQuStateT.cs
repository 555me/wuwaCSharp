namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetWuYinQuStateT
{
	public string WuYinQuName { get; set; }

	public EWuYinQuState State { get; set; }

	public ISetWuYinQuStateT()
	{
		WuYinQuName = null;
		State = EWuYinQuState.End;
	}
}
