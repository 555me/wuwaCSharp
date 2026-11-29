using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInitStateStandbyT
{
	public EInitStateType Type { get; set; }

	public List<string> StandbyTags { get; set; }

	public List<int> EmotionBubbleIds { get; set; }

	public List<IConditionGroupT> Conditions { get; set; }

	public EAiWanderType Wander { get; set; }

	public byte NullMask { get; set; }

	public IInitStateStandbyT()
	{
		Type = EInitStateType.Birth;
		StandbyTags = null;
		EmotionBubbleIds = null;
		Conditions = null;
		Wander = EAiWanderType.None;
		NullMask = 0;
	}
}
