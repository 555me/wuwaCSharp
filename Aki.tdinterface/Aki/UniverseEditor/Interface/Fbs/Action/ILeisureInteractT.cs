namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILeisureInteractT
{
	public TLeisureInteractOptionUnion Option { get; set; }

	public int SceneEntity { get; set; }

	public byte NullMask { get; set; }

	public ILeisureInteractT()
	{
		Option = null;
		SceneEntity = 0;
		NullMask = 0;
	}
}
