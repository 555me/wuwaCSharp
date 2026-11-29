using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStateRepPerfEffectsT
{
	public EStateRepPerfType Type { get; set; }

	public List<int> GamePlayCues { get; set; }

	public IStateRepPerfEffectsT()
	{
		Type = EStateRepPerfType.SkillId;
		GamePlayCues = null;
	}
}
