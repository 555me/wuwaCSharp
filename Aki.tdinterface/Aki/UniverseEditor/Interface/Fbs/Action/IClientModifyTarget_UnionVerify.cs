using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IClientModifyTarget_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IClientModifyTarget_Union)typeId switch
		{
			IClientModifyTarget_Union.IClientModifyTarget => IClientModifyTargetVerify.Verify(verifier, tablePos), 
			IClientModifyTarget_Union.IClientModifySelfTarget => IClientModifySelfTargetVerify.Verify(verifier, tablePos), 
			IClientModifyTarget_Union.IClientModifyPlayerTarget => IClientModifyPlayerTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
