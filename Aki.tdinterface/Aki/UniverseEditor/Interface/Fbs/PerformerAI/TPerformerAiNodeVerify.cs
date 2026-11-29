using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public static class TPerformerAiNodeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPerformerAiNode)typeId switch
		{
			TPerformerAiNode.IPerformerAiProbability => IPerformerAiProbabilityVerify.Verify(verifier, tablePos), 
			TPerformerAiNode.IPerformerAiSelector => IPerformerAiSelectorVerify.Verify(verifier, tablePos), 
			TPerformerAiNode.IPerformerAiSequence => IPerformerAiSequenceVerify.Verify(verifier, tablePos), 
			TPerformerAiNode.IPerformerAiStart => IPerformerAiStartVerify.Verify(verifier, tablePos), 
			TPerformerAiNode.IPerformerAiTask => IPerformerAiTaskVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
