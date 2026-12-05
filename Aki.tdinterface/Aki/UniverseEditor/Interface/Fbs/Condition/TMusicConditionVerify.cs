using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class TMusicConditionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TMusicCondition)typeId switch
		{
			TMusicCondition.ICheckFlForestMusicBeats => ICheckFlForestMusicBeatsVerify.Verify(verifier, tablePos), 
			TMusicCondition.ICheckHcMusicBeats => ICheckHcMusicBeatsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
