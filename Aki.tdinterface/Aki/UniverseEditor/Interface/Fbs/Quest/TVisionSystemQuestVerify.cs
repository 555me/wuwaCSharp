using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TVisionSystemQuestVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TVisionSystemQuest)typeId switch
		{
			TVisionSystemQuest.IVisionSystemQuestDoIdentify => IVisionSystemQuestDoIdentifyVerify.Verify(verifier, tablePos), 
			TVisionSystemQuest.IVisionSystemQuestSetActivated => IVisionSystemQuestSetActivatedVerify.Verify(verifier, tablePos), 
			TVisionSystemQuest.IVisionSystemQuestTargetLevel => IVisionSystemQuestTargetLevelVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
