namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IInitNpcPerformStateT
{
	public string Type { get; set; }

	public string State { get; set; }

	public IInitNpcPerformStateT()
	{
		Type = null;
		State = null;
	}
}
