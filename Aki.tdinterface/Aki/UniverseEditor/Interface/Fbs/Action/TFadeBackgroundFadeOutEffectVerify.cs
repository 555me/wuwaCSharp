using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TFadeBackgroundFadeOutEffectVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TFadeBackgroundFadeOutEffect)typeId switch
		{
			TFadeBackgroundFadeOutEffect.IFadeBackgroundFadeOutEffectBlack => IFadeBackgroundFadeOutEffectBlackVerify.Verify(verifier, tablePos), 
			TFadeBackgroundFadeOutEffect.IFadeBackgroundFadeOutEffectScreenEffect => IFadeBackgroundFadeOutEffectScreenEffectVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
