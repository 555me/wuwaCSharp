namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILogT
{
	public string Level { get; set; }

	public string Content { get; set; }

	public ILogT()
	{
		Level = null;
		Content = null;
	}
}
