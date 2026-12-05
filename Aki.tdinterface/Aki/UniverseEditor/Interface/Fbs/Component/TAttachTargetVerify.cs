using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TAttachTargetVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TAttachTarget)typeId switch
		{
			TAttachTarget.IActorAttachTarget => IActorAttachTargetVerify.Verify(verifier, tablePos), 
			TAttachTarget.IDynamicAttachTarget => IDynamicAttachTargetVerify.Verify(verifier, tablePos), 
			TAttachTarget.IEntityAttachTarget => IEntityAttachTargetVerify.Verify(verifier, tablePos), 
			TAttachTarget.IPlayerAttachTarget => IPlayerAttachTargetVerify.Verify(verifier, tablePos), 
			TAttachTarget.IPointAttachTarget => IPointAttachTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
