namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ILoopTeleportClientLogicItemBaseT
{
	public ELoopTeleportClientLogicType Type { get; set; }

	public ILoopTeleportClientLogicItemBaseT()
	{
		Type = ELoopTeleportClientLogicType.PlayEffect;
	}
}
