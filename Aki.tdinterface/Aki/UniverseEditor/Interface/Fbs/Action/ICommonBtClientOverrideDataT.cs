namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonBtClientOverrideDataT
{
	public int TaskId { get; set; }

	public string Data { get; set; }

	public ICommonBtClientOverrideDataT()
	{
		TaskId = 0;
		Data = null;
	}
}
