namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ILevelPlayInfoMappingBaseT
{
	public ELevelPlayInfoMappingType Type { get; set; }

	public ILevelPlayInfoMappingBaseT()
	{
		Type = ELevelPlayInfoMappingType.PunishReport;
	}
}
