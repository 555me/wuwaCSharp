using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TCustomScreenVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCustomScreen)typeId switch
		{
			TCustomScreen.ICustomScreenBackgroundImage => ICustomScreenBackgroundImageVerify.Verify(verifier, tablePos), 
			TCustomScreen.ICustomScreenLoading => ICustomScreenLoadingVerify.Verify(verifier, tablePos), 
			TCustomScreen.ICustomScreenSpine => ICustomScreenSpineVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
