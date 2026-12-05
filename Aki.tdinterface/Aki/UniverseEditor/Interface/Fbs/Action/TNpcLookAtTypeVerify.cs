using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TNpcLookAtTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TNpcLookAtType)typeId switch
		{
			TNpcLookAtType.INpcLookAtEntity => INpcLookAtEntityVerify.Verify(verifier, tablePos), 
			TNpcLookAtType.INpcLookAtPlayer => INpcLookAtPlayerVerify.Verify(verifier, tablePos), 
			TNpcLookAtType.INpcLookAtPosition => INpcLookAtPositionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
