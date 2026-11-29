using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IDefaultLookAtType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDefaultLookAtType_Union)typeId switch
		{
			IDefaultLookAtType_Union.IDefaultLookAtType => IDefaultLookAtTypeVerify.Verify(verifier, tablePos), 
			IDefaultLookAtType_Union.ILookAtBubbleEntity => ILookAtBubbleEntityVerify.Verify(verifier, tablePos), 
			IDefaultLookAtType_Union.ILookAtTarget => ILookAtTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
