namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public class IPerformerAiAlwaysFalseDecoratorT
{
	public EPerformerAiDecoratorType Type { get; set; }

	public IPerformerAiAlwaysFalseDecoratorT()
	{
		Type = EPerformerAiDecoratorType.Condition;
	}
}
