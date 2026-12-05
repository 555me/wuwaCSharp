namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcDeviceGradeConfigT
{
	public IPasserbyNpcSpawnCountOverrideT SpawnCountOverride { get; set; }

	public IPasserbyNpcDeviceGradeConfigT()
	{
		SpawnCountOverride = null;
	}
}
