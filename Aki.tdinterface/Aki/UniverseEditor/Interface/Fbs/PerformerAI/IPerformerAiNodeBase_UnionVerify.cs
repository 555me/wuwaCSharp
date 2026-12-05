using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public static class IPerformerAiNodeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPerformerAiNodeBase_Union)typeId switch
		{
			IPerformerAiNodeBase_Union.IPerformerAiNodeBase => IPerformerAiNodeBaseVerify.Verify(verifier, tablePos), 
			IPerformerAiNodeBase_Union.IPerformerAiStart => IPerformerAiStartVerify.Verify(verifier, tablePos), 
			IPerformerAiNodeBase_Union.IPerformerAiSequence => IPerformerAiSequenceVerify.Verify(verifier, tablePos), 
			IPerformerAiNodeBase_Union.IPerformerAiSelector => IPerformerAiSelectorVerify.Verify(verifier, tablePos), 
			IPerformerAiNodeBase_Union.IPerformerAiTask => IPerformerAiTaskVerify.Verify(verifier, tablePos), 
			IPerformerAiNodeBase_Union.IPerformerAiProbability => IPerformerAiProbabilityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
