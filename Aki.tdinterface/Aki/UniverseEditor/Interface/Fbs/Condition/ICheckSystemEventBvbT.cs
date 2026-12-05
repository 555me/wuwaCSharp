using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckSystemEventBvbT
{
	public ECondition Type { get; set; }

	public EBvbEventName EventName { get; set; }

	public ICheckSystemEventBvbT()
	{
		Type = ECondition.CompareVar;
		EventName = EBvbEventName.AIEvolution;
	}
}
