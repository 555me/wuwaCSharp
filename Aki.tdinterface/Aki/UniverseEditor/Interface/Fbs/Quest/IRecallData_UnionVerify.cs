using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IRecallData_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRecallData_Union)typeId switch
		{
			IRecallData_Union.IRecallData => IRecallDataVerify.Verify(verifier, tablePos), 
			IRecallData_Union.IQuestRecallData => IQuestRecallDataVerify.Verify(verifier, tablePos), 
			IRecallData_Union.ILevelPlayRecallData => ILevelPlayRecallDataVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
