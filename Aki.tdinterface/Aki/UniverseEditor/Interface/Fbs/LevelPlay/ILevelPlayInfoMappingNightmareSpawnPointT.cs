using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ILevelPlayInfoMappingNightmareSpawnPointT
{
	public ELevelPlayInfoMappingType Type { get; set; }

	public int LevelPlayId { get; set; }

	public List<string> Vars { get; set; }

	public List<int> DefaultValues { get; set; }

	public byte NullMask { get; set; }

	public ILevelPlayInfoMappingNightmareSpawnPointT()
	{
		Type = ELevelPlayInfoMappingType.PunishReport;
		LevelPlayId = 0;
		Vars = null;
		DefaultValues = null;
		NullMask = 0;
	}
}
