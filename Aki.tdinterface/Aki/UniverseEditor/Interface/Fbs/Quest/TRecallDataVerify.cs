using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TRecallDataVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TRecallData)typeId switch
		{
			TRecallData.ILevelPlayRecallData => ILevelPlayRecallDataVerify.Verify(verifier, tablePos), 
			TRecallData.IQuestRecallData => IQuestRecallDataVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
