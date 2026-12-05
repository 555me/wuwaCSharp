using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TLookAtTargetVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TLookAtTarget)typeId switch
		{
			TLookAtTarget.ILookAtTargetEntity => ILookAtTargetEntityVerify.Verify(verifier, tablePos), 
			TLookAtTarget.ILookAtTargetPlayer => ILookAtTargetPlayerVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
