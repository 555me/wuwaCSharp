using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IVisualNovelPlayScreenEffectConfigBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVisualNovelPlayScreenEffectConfigBase_Union)typeId switch
		{
			IVisualNovelPlayScreenEffectConfigBase_Union.IVisualNovelPlayScreenEffectConfigBase => IVisualNovelPlayScreenEffectConfigBaseVerify.Verify(verifier, tablePos), 
			IVisualNovelPlayScreenEffectConfigBase_Union.IVisualNovelPlayScreenEffectOneShot => IVisualNovelPlayScreenEffectOneShotVerify.Verify(verifier, tablePos), 
			IVisualNovelPlayScreenEffectConfigBase_Union.IVisualNovelPlayScreenEffectPersistent => IVisualNovelPlayScreenEffectPersistentVerify.Verify(verifier, tablePos), 
			IVisualNovelPlayScreenEffectConfigBase_Union.IVisualNovelPlayScreenEffectCustom => IVisualNovelPlayScreenEffectCustomVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
