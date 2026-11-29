using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class IGiantResponseType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IGiantResponseType_Union)typeId switch
		{
			IGiantResponseType_Union.IGiantResponseType => IGiantResponseTypeVerify.Verify(verifier, tablePos), 
			IGiantResponseType_Union.IGiantResponsePlayAnimation => IGiantResponsePlayAnimationVerify.Verify(verifier, tablePos), 
			IGiantResponseType_Union.IGiantResponsePlayFlow => IGiantResponsePlayFlowVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
