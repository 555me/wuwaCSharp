using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPilotThrowTargetT
{
	public string TidTargetName { get; set; }

	public IVectorInfoT Position { get; set; }

	public EPilotThrowPointVisualType VisualType { get; set; }

	public IConditionGroupT Conditions { get; set; }

	public bool IsQuest { get; set; }

	public float UiScale { get; set; }

	public byte NullMask { get; set; }

	public IPilotThrowTargetT()
	{
		TidTargetName = null;
		Position = null;
		VisualType = EPilotThrowPointVisualType.Normal;
		Conditions = null;
		IsQuest = false;
		UiScale = 0f;
		NullMask = 0;
	}
}
