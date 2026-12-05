using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class TOnlinePlayerConditionTargetVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TOnlinePlayerConditionTarget)typeId switch
		{
			TOnlinePlayerConditionTarget.IOnlinePlayerConditionTargetHost => IOnlinePlayerConditionTargetHostVerify.Verify(verifier, tablePos), 
			TOnlinePlayerConditionTarget.IOnlinePlayerConditionTargetParticipator => IOnlinePlayerConditionTargetParticipatorVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
