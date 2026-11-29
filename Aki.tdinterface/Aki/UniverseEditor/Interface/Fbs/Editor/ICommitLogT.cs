namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class ICommitLogT
{
	public string Date { get; set; }

	public string Log { get; set; }

	public ICommitLogT()
	{
		Date = null;
		Log = null;
	}
}
