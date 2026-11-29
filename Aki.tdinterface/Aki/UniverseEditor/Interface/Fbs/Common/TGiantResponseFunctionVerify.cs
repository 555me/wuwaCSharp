using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class TGiantResponseFunctionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TGiantResponseFunction)typeId switch
		{
			TGiantResponseFunction.IGiantResponsePlayAnimation => IGiantResponsePlayAnimationVerify.Verify(verifier, tablePos), 
			TGiantResponseFunction.IGiantResponsePlayFlow => IGiantResponsePlayFlowVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
