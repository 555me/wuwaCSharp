using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IFadeBackgroundFadeInEffectTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFadeBackgroundFadeInEffectTypeBase_Union)typeId switch
		{
			IFadeBackgroundFadeInEffectTypeBase_Union.IFadeBackgroundFadeInEffectTypeBase => IFadeBackgroundFadeInEffectTypeBaseVerify.Verify(verifier, tablePos), 
			IFadeBackgroundFadeInEffectTypeBase_Union.IFadeBackgroundFadeInEffectBlack => IFadeBackgroundFadeInEffectBlackVerify.Verify(verifier, tablePos), 
			IFadeBackgroundFadeInEffectTypeBase_Union.IFadeBackgroundFadeInEffectScreenEffect => IFadeBackgroundFadeInEffectScreenEffectVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
