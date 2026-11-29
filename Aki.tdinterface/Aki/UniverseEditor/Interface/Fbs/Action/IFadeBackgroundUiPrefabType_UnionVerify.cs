using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IFadeBackgroundUiPrefabType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFadeBackgroundUiPrefabType_Union)typeId switch
		{
			IFadeBackgroundUiPrefabType_Union.IFadeBackgroundUiPrefabType => IFadeBackgroundUiPrefabTypeVerify.Verify(verifier, tablePos), 
			IFadeBackgroundUiPrefabType_Union.IFadeBackgroundUiPrefabBlackScreenWhiteText => IFadeBackgroundUiPrefabBlackScreenWhiteTextVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
