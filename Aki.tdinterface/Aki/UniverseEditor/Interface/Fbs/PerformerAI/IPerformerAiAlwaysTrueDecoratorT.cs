namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public class IPerformerAiAlwaysTrueDecoratorT
{
	public EPerformerAiDecoratorType Type { get; set; }

	public IPerformerAiAlwaysTrueDecoratorT()
	{
		Type = EPerformerAiDecoratorType.Condition;
	}
}
