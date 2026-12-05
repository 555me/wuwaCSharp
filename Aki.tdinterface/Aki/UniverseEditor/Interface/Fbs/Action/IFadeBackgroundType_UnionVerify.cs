using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IFadeBackgroundType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFadeBackgroundType_Union)typeId switch
		{
			IFadeBackgroundType_Union.IFadeBackgroundType => IFadeBackgroundTypeVerify.Verify(verifier, tablePos), 
			IFadeBackgroundType_Union.IFadeBackgroundSpine => IFadeBackgroundSpineVerify.Verify(verifier, tablePos), 
			IFadeBackgroundType_Union.IFadeBackgroundImage => IFadeBackgroundImageVerify.Verify(verifier, tablePos), 
			IFadeBackgroundType_Union.IFadeBackgroundUiPrefab => IFadeBackgroundUiPrefabVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
