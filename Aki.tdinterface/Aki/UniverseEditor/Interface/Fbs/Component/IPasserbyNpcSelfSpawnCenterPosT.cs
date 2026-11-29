namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcSelfSpawnCenterPosT
{
	public EPasserbyNpcSpawnCenterPosType Type { get; set; }

	public IPasserbyNpcSelfSpawnCenterPosT()
	{
		Type = EPasserbyNpcSpawnCenterPosType.Self;
	}
}
