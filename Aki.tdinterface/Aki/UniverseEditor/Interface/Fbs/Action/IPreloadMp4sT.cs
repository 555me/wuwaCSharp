using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPreloadMp4sT
{
	public EPreloadObjectType Type { get; set; }

	public List<string> Mp4s { get; set; }

	public IPreloadMp4sT()
	{
		Type = EPreloadObjectType.PreloadTrialCharacterForSkill;
		Mp4s = null;
	}
}
