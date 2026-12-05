using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IFadeBackgroundFadeOutEffectTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFadeBackgroundFadeOutEffectTypeBase_Union)typeId switch
		{
			IFadeBackgroundFadeOutEffectTypeBase_Union.IFadeBackgroundFadeOutEffectTypeBase => IFadeBackgroundFadeOutEffectTypeBaseVerify.Verify(verifier, tablePos), 
			IFadeBackgroundFadeOutEffectTypeBase_Union.IFadeBackgroundFadeOutEffectBlack => IFadeBackgroundFadeOutEffectBlackVerify.Verify(verifier, tablePos), 
			IFadeBackgroundFadeOutEffectTypeBase_Union.IFadeBackgroundFadeOutEffectScreenEffect => IFadeBackgroundFadeOutEffectScreenEffectVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
