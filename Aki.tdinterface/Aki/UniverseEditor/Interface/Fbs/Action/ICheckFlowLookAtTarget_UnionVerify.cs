using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ICheckFlowLookAtTarget_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICheckFlowLookAtTarget_Union)typeId switch
		{
			ICheckFlowLookAtTarget_Union.ICheckFlowLookAtTarget => ICheckFlowLookAtTargetVerify.Verify(verifier, tablePos), 
			ICheckFlowLookAtTarget_Union.ICheckFlowLookAtEntity => ICheckFlowLookAtEntityVerify.Verify(verifier, tablePos), 
			ICheckFlowLookAtTarget_Union.ICheckFlowLookAtPlayer => ICheckFlowLookAtPlayerVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
