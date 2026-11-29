namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INavMeshSourceTypeBaseT
{
	public ENavMeshSourceType Type { get; set; }

	public INavMeshSourceTypeBaseT()
	{
		Type = ENavMeshSourceType.AkiEntitySource;
	}
}
