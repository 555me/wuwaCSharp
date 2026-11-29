namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcSpawnCenterPosBaseT
{
	public EPasserbyNpcSpawnCenterPosType Type { get; set; }

	public IPasserbyNpcSpawnCenterPosBaseT()
	{
		Type = EPasserbyNpcSpawnCenterPosType.Self;
	}
}
