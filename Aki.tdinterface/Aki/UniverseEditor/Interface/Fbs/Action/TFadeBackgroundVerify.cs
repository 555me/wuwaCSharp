using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TFadeBackgroundVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TFadeBackground)typeId switch
		{
			TFadeBackground.IFadeBackgroundImage => IFadeBackgroundImageVerify.Verify(verifier, tablePos), 
			TFadeBackground.IFadeBackgroundSpine => IFadeBackgroundSpineVerify.Verify(verifier, tablePos), 
			TFadeBackground.IFadeBackgroundUiPrefab => IFadeBackgroundUiPrefabVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
