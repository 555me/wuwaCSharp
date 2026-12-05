namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcSpawnCountOverrideT
{
	public int PcSpawnCount { get; set; }

	public int MobileSpawnCount { get; set; }

	public byte NullMask { get; set; }

	public IPasserbyNpcSpawnCountOverrideT()
	{
		PcSpawnCount = 0;
		MobileSpawnCount = 0;
		NullMask = 0;
	}
}
