using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class IOnlinePlayerConditionTarget_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IOnlinePlayerConditionTarget_Union)typeId switch
		{
			IOnlinePlayerConditionTarget_Union.IOnlinePlayerConditionTarget => IOnlinePlayerConditionTargetVerify.Verify(verifier, tablePos), 
			IOnlinePlayerConditionTarget_Union.IOnlinePlayerConditionTargetHost => IOnlinePlayerConditionTargetHostVerify.Verify(verifier, tablePos), 
			IOnlinePlayerConditionTarget_Union.IOnlinePlayerConditionTargetParticipator => IOnlinePlayerConditionTargetParticipatorVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
