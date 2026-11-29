using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TFadeBackgroundFadeInEffectVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TFadeBackgroundFadeInEffect)typeId switch
		{
			TFadeBackgroundFadeInEffect.IFadeBackgroundFadeInEffectBlack => IFadeBackgroundFadeInEffectBlackVerify.Verify(verifier, tablePos), 
			TFadeBackgroundFadeInEffect.IFadeBackgroundFadeInEffectScreenEffect => IFadeBackgroundFadeInEffectScreenEffectVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
