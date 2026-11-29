namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IScanDirectoryT
{
	public bool IsEnable { get; set; }

	public string Path { get; set; }

	public IScanDirectoryT()
	{
		IsEnable = false;
		Path = null;
	}
}
