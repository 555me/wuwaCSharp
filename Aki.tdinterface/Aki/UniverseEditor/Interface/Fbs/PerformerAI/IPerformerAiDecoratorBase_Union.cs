namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public enum IPerformerAiDecoratorBase_Union : byte
{
	NONE,
	IPerformerAiDecoratorBase,
	IPerformerAiConditionDecorator,
	IPerformerAiAlwaysFalseDecorator,
	IPerformerAiAlwaysTrueDecorator,
	IPerformerAiDoOnceDecorator,
	IPerformerAiCoolDownDecorator
}
