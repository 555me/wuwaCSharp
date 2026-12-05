using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISetSpineAnimationType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISetSpineAnimationType_Union)typeId switch
		{
			ISetSpineAnimationType_Union.ISetSpineAnimationType => ISetSpineAnimationTypeVerify.Verify(verifier, tablePos), 
			ISetSpineAnimationType_Union.IPlaySpineAnimation => IPlaySpineAnimationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
