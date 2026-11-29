using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IBattleStatePerceptionBehaviorType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IBattleStatePerceptionBehaviorType_Union)typeId switch
		{
			IBattleStatePerceptionBehaviorType_Union.IBattleStatePerceptionBehaviorType => IBattleStatePerceptionBehaviorTypeVerify.Verify(verifier, tablePos), 
			IBattleStatePerceptionBehaviorType_Union.IPerceptionNotifyGatherToEntity => IPerceptionNotifyGatherToEntityVerify.Verify(verifier, tablePos), 
			IBattleStatePerceptionBehaviorType_Union.IPerceptionNotifyGatherToPlayer => IPerceptionNotifyGatherToPlayerVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
