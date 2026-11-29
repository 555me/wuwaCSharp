namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INavMeshComponentT
{
	public bool Disabled { get; set; }

	public INavMeshAkiEntitySourceT Source { get; set; }

	public byte NullMask { get; set; }

	public INavMeshComponentT()
	{
		Disabled = false;
		Source = null;
		NullMask = 0;
	}
}
