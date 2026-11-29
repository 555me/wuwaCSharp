using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ILookAtTargetBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ILookAtTargetBase_Union)typeId switch
		{
			ILookAtTargetBase_Union.ILookAtTargetBase => ILookAtTargetBaseVerify.Verify(verifier, tablePos), 
			ILookAtTargetBase_Union.ILookAtTargetEntity => ILookAtTargetEntityVerify.Verify(verifier, tablePos), 
			ILookAtTargetBase_Union.ILookAtTargetPlayer => ILookAtTargetPlayerVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
