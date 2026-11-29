using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICompleteGuideT
{
	public EGuideTriggerType Type { get; set; }

	public List<ICondition2_UnionUnion> Conditions { get; set; }

	public int GuideId { get; set; }

	public byte NullMask { get; set; }

	public ICompleteGuideT()
	{
		Type = EGuideTriggerType.BeginnerGuide;
		Conditions = null;
		GuideId = 0;
		NullMask = 0;
	}
}
