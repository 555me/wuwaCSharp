using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IAdjustFixedLookAtTargetBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAdjustFixedLookAtTargetBase_Union)typeId switch
		{
			IAdjustFixedLookAtTargetBase_Union.IAdjustFixedLookAtTargetBase => IAdjustFixedLookAtTargetBaseVerify.Verify(verifier, tablePos), 
			IAdjustFixedLookAtTargetBase_Union.IAdjustFixedLookAtTargetRangeEntity => IAdjustFixedLookAtTargetRangeEntityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
