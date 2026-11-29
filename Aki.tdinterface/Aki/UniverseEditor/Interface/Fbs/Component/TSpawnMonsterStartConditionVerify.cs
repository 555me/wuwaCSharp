using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TSpawnMonsterStartConditionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSpawnMonsterStartCondition)typeId switch
		{
			TSpawnMonsterStartCondition.IImmediateStartCondition => IImmediateStartConditionVerify.Verify(verifier, tablePos), 
			TSpawnMonsterStartCondition.ITriggerRangeStartCondition => ITriggerRangeStartConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
