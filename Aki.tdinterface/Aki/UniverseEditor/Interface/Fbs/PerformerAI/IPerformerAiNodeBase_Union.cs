namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public enum IPerformerAiNodeBase_Union : byte
{
	NONE,
	IPerformerAiNodeBase,
	IPerformerAiStart,
	IPerformerAiSequence,
	IPerformerAiSelector,
	IPerformerAiTask,
	IPerformerAiProbability
}
