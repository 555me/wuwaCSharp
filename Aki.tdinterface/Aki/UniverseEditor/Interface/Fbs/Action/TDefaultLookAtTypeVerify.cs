using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TDefaultLookAtTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TDefaultLookAtType)typeId switch
		{
			TDefaultLookAtType.ILookAtBubbleEntity => ILookAtBubbleEntityVerify.Verify(verifier, tablePos), 
			TDefaultLookAtType.ILookAtTarget => ILookAtTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
