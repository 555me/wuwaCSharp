using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPreloadTrialCharacterForSkillT
{
	public EPreloadObjectType Type { get; set; }

	public List<ICharacterGroupNewT> CharacterGroupNew { get; set; }

	public IPreloadTrialCharacterForSkillT()
	{
		Type = EPreloadObjectType.PreloadTrialCharacterForSkill;
		CharacterGroupNew = null;
	}
}
