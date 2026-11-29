using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IProceduralVisualBaseT
{
	public EProceduralVisualType Type { get; set; }

	public IConditionGroupT Condition { get; set; }

	public IProceduralVisualBaseT()
	{
		Type = EProceduralVisualType.LookAt;
		Condition = null;
	}
}
