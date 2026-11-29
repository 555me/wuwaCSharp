using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class IMusicBeatsConditionBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMusicBeatsConditionBase_Union)typeId switch
		{
			IMusicBeatsConditionBase_Union.IMusicBeatsConditionBase => IMusicBeatsConditionBaseVerify.Verify(verifier, tablePos), 
			IMusicBeatsConditionBase_Union.ICheckHcMusicBeats => ICheckHcMusicBeatsVerify.Verify(verifier, tablePos), 
			IMusicBeatsConditionBase_Union.ICheckFlForestMusicBeats => ICheckFlForestMusicBeatsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
