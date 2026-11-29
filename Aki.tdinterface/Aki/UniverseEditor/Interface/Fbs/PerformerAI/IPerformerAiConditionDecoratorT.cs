using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public class IPerformerAiConditionDecoratorT
{
	public EPerformerAiDecoratorType Type { get; set; }

	public IConditionGroupT Condition { get; set; }

	public bool Reverse { get; set; }

	public EPerformerAiAbortType AbortType { get; set; }

	public byte NullMask { get; set; }

	public IPerformerAiConditionDecoratorT()
	{
		Type = EPerformerAiDecoratorType.Condition;
		Condition = null;
		Reverse = false;
		AbortType = EPerformerAiAbortType.None;
		NullMask = 0;
	}
}
