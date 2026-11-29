using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TPhysicsAttachTargetVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPhysicsAttachTarget)typeId switch
		{
			TPhysicsAttachTarget.IActorAttachTarget => IActorAttachTargetVerify.Verify(verifier, tablePos), 
			TPhysicsAttachTarget.IEntityAttachTarget => IEntityAttachTargetVerify.Verify(verifier, tablePos), 
			TPhysicsAttachTarget.IPointAttachTarget => IPointAttachTargetVerify.Verify(verifier, tablePos), 
			TPhysicsAttachTarget.IDynamicAttachTarget => IDynamicAttachTargetVerify.Verify(verifier, tablePos), 
			TPhysicsAttachTarget.IPlayerAttachTarget => IPlayerAttachTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
