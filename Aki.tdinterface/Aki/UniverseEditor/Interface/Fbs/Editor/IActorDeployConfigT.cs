namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IActorDeployConfigT
{
	public string Folder { get; set; }

	public string SubFolder { get; set; }

	public IActorDeployConfigT()
	{
		Folder = null;
		SubFolder = null;
	}
}
