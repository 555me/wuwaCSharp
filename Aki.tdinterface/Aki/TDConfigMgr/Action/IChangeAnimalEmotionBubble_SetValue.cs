using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IChangeAnimalEmotionBubble_SetValue
{
	public EExecClientBattleActionType Type;

	public List<int> AnimalEntityIds;

	public string MontagePath;

	public string EmotionName;
}
