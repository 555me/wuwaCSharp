using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TBattleStatePerceptionBehaviorVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TBattleStatePerceptionBehavior)typeId switch
		{
			TBattleStatePerceptionBehavior.IPerceptionNotifyGatherToEntity => IPerceptionNotifyGatherToEntityVerify.Verify(verifier, tablePos), 
			TBattleStatePerceptionBehavior.IPerceptionNotifyGatherToPlayer => IPerceptionNotifyGatherToPlayerVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
