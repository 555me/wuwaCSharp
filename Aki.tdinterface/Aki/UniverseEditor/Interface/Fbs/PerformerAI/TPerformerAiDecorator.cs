namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public enum TPerformerAiDecorator : byte
{
	NONE,
	IPerformerAiAlwaysFalseDecorator,
	IPerformerAiAlwaysTrueDecorator,
	IPerformerAiConditionDecorator,
	IPerformerAiCoolDownDecorator,
	IPerformerAiDoOnceDecorator
}
