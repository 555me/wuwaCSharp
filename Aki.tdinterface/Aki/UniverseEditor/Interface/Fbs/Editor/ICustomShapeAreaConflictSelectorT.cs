using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class ICustomShapeAreaConflictSelectorT
{
	public EAreaConflictSelector Type { get; set; }

	public TAreaConflictCheckTriggerShapeUnion Shape { get; set; }

	public IVectorInfoT Rotator { get; set; }

	public ICustomShapeAreaConflictSelectorT()
	{
		Type = EAreaConflictSelector.Quest;
		Shape = null;
		Rotator = null;
	}
}
