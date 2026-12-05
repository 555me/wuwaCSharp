using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IVisionSystemQuestBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVisionSystemQuestBase_Union)typeId switch
		{
			IVisionSystemQuestBase_Union.IVisionSystemQuestBase => IVisionSystemQuestBaseVerify.Verify(verifier, tablePos), 
			IVisionSystemQuestBase_Union.IVisionSystemQuestTargetLevel => IVisionSystemQuestTargetLevelVerify.Verify(verifier, tablePos), 
			IVisionSystemQuestBase_Union.IVisionSystemQuestSetActivated => IVisionSystemQuestSetActivatedVerify.Verify(verifier, tablePos), 
			IVisionSystemQuestBase_Union.IVisionSystemQuestDoIdentify => IVisionSystemQuestDoIdentifyVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
