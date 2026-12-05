using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ILevelPlayInfoMappingPunishReportT
{
	public ELevelPlayInfoMappingType Type { get; set; }

	public int LevelPlayId { get; set; }

	public List<string> Vars { get; set; }

	public List<int> Chests { get; set; }

	public byte NullMask { get; set; }

	public ILevelPlayInfoMappingPunishReportT()
	{
		Type = ELevelPlayInfoMappingType.PunishReport;
		LevelPlayId = 0;
		Vars = null;
		Chests = null;
		NullMask = 0;
	}
}
