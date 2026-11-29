namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INavMeshAkiEntitySourceT
{
	public ENavMeshSourceType Type { get; set; }

	public int SourceId { get; set; }

	public INavMeshAkiEntitySourceT()
	{
		Type = ENavMeshSourceType.AkiEntitySource;
		SourceId = 0;
	}
}
