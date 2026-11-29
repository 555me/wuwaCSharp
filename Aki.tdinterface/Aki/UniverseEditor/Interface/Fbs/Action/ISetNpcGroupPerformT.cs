namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetNpcGroupPerformT
{
	public string Key { get; set; }

	public TSetNpcGroupPerformTypeUnion PerformType { get; set; }

	public bool IsWaitActionFinish { get; set; }

	public byte NullMask { get; set; }

	public ISetNpcGroupPerformT()
	{
		Key = null;
		PerformType = null;
		IsWaitActionFinish = false;
		NullMask = 0;
	}
}
