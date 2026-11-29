using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IInteractStyleBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IInteractStyleBase_Union)typeId switch
		{
			IInteractStyleBase_Union.IInteractStyleBase => IInteractStyleBaseVerify.Verify(verifier, tablePos), 
			IInteractStyleBase_Union.IInteractStylePanorama => IInteractStylePanoramaVerify.Verify(verifier, tablePos), 
			IInteractStyleBase_Union.IInteractStyleDarkTideDropItem => IInteractStyleDarkTideDropItemVerify.Verify(verifier, tablePos), 
			IInteractStyleBase_Union.IInteractStyleEntityPart => IInteractStyleEntityPartVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
