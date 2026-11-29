namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public class IPerformerAiDecoratorBaseT
{
	public EPerformerAiDecoratorType Type { get; set; }

	public IPerformerAiDecoratorBaseT()
	{
		Type = EPerformerAiDecoratorType.Condition;
	}
}
