using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IAtomicProcessT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public IAtomicProcessStoveCoreFallT AtomicProcessType { get; set; }

	public IAtomicProcessT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		AtomicProcessType = null;
	}
}
