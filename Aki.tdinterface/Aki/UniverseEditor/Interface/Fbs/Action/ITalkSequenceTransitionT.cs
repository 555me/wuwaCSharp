namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkSequenceTransitionT
{
	public string OptionText { get; set; }

	public string OptionTextKey { get; set; }

	public int NextSequenceIndex { get; set; }

	public ITalkSequenceTransitionT()
	{
		OptionText = null;
		OptionTextKey = null;
		NextSequenceIndex = 0;
	}
}
