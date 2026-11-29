using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeAnimalEmotionBubbleT
{
	public EExecClientBattleActionType Type { get; set; }

	public List<int> AnimalEntityIds { get; set; }

	public string MontagePath { get; set; }

	public string EmotionName { get; set; }

	public IChangeAnimalEmotionBubbleT()
	{
		Type = EExecClientBattleActionType.SendTagEventToControlCharacter;
		AnimalEntityIds = null;
		MontagePath = null;
		EmotionName = null;
	}
}
