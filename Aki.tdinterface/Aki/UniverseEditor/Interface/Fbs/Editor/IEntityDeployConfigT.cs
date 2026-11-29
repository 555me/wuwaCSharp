namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IEntityDeployConfigT
{
	public string Folder { get; set; }

	public string SubFolder { get; set; }

	public IEntityDeployConfigT()
	{
		Folder = null;
		SubFolder = null;
	}
}
