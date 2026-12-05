using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ILevelPlayInfoMappingSoaringChallengeT
{
	public ELevelPlayInfoMappingType Type { get; set; }

	public int LevelPlayId { get; set; }

	public List<string> Vars { get; set; }

	public byte NullMask { get; set; }

	public ILevelPlayInfoMappingSoaringChallengeT()
	{
		Type = ELevelPlayInfoMappingType.PunishReport;
		LevelPlayId = 0;
		Vars = null;
		NullMask = 0;
	}
}
