namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITetrisSingleIndexGridT
{
	public int Index { get; set; }

	public ITetrisSingleGridT Value { get; set; }

	public ITetrisSingleIndexGridT()
	{
		Index = 0;
		Value = null;
	}
}
