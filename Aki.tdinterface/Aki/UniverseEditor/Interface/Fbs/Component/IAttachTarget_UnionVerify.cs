using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IAttachTarget_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAttachTarget_Union)typeId switch
		{
			IAttachTarget_Union.IAttachTarget => IAttachTargetVerify.Verify(verifier, tablePos), 
			IAttachTarget_Union.IActorAttachTarget => IActorAttachTargetVerify.Verify(verifier, tablePos), 
			IAttachTarget_Union.IEntityAttachTarget => IEntityAttachTargetVerify.Verify(verifier, tablePos), 
			IAttachTarget_Union.IDynamicAttachTarget => IDynamicAttachTargetVerify.Verify(verifier, tablePos), 
			IAttachTarget_Union.IPlayerAttachTarget => IPlayerAttachTargetVerify.Verify(verifier, tablePos), 
			IAttachTarget_Union.IPointAttachTarget => IPointAttachTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
