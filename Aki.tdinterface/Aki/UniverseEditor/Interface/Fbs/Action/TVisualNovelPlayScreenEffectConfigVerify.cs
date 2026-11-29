using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TVisualNovelPlayScreenEffectConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TVisualNovelPlayScreenEffectConfig)typeId switch
		{
			TVisualNovelPlayScreenEffectConfig.IVisualNovelPlayScreenEffectCustom => IVisualNovelPlayScreenEffectCustomVerify.Verify(verifier, tablePos), 
			TVisualNovelPlayScreenEffectConfig.IVisualNovelPlayScreenEffectOneShot => IVisualNovelPlayScreenEffectOneShotVerify.Verify(verifier, tablePos), 
			TVisualNovelPlayScreenEffectConfig.IVisualNovelPlayScreenEffectPersistent => IVisualNovelPlayScreenEffectPersistentVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
