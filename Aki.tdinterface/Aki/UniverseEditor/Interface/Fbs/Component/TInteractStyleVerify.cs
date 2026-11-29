using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TInteractStyleVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TInteractStyle)typeId switch
		{
			TInteractStyle.IInteractStyleDarkTideDropItem => IInteractStyleDarkTideDropItemVerify.Verify(verifier, tablePos), 
			TInteractStyle.IInteractStyleEntityPart => IInteractStyleEntityPartVerify.Verify(verifier, tablePos), 
			TInteractStyle.IInteractStylePanorama => IInteractStylePanoramaVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
