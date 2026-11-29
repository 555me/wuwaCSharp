using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TClientModifyTargetVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TClientModifyTarget)typeId switch
		{
			TClientModifyTarget.IClientModifyPlayerTarget => IClientModifyPlayerTargetVerify.Verify(verifier, tablePos), 
			TClientModifyTarget.IClientModifySelfTarget => IClientModifySelfTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
