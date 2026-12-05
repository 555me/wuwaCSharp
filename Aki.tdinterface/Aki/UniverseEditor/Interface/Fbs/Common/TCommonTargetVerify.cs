using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class TCommonTargetVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCommonTarget)typeId switch
		{
			TCommonTarget.IAssistCharacterTarget => IAssistCharacterTargetVerify.Verify(verifier, tablePos), 
			TCommonTarget.IPlayerTarget => IPlayerTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
