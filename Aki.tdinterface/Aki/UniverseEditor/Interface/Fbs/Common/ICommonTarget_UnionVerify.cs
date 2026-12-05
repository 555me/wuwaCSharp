using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class ICommonTarget_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICommonTarget_Union)typeId switch
		{
			ICommonTarget_Union.ICommonTarget => ICommonTargetVerify.Verify(verifier, tablePos), 
			ICommonTarget_Union.IPlayerTarget => IPlayerTargetVerify.Verify(verifier, tablePos), 
			ICommonTarget_Union.IAssistCharacterTarget => IAssistCharacterTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
