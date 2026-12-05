using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRemovePreloadResourceTrialCharacterT
{
	public ERemovePreloadResourceObjectType Type { get; set; }

	public List<int> CharacterGroup { get; set; }

	public IRemovePreloadResourceTrialCharacterT()
	{
		Type = ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter;
		CharacterGroup = null;
	}
}
