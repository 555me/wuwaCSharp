using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TCheckFlowLookAtTargetVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCheckFlowLookAtTarget)typeId switch
		{
			TCheckFlowLookAtTarget.ICheckFlowLookAtEntity => ICheckFlowLookAtEntityVerify.Verify(verifier, tablePos), 
			TCheckFlowLookAtTarget.ICheckFlowLookAtPlayer => ICheckFlowLookAtPlayerVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
