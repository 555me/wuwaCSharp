namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public class IPerformerAiDoOnceDecoratorT
{
	public EPerformerAiDecoratorType Type { get; set; }

	public IPerformerAiDoOnceDecoratorT()
	{
		Type = EPerformerAiDecoratorType.Condition;
	}
}
