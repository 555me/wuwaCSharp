using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IVisualNovelStopScreenEffectConfigBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVisualNovelStopScreenEffectConfigBase_Union)typeId switch
		{
			IVisualNovelStopScreenEffectConfigBase_Union.IVisualNovelStopScreenEffectConfigBase => IVisualNovelStopScreenEffectConfigBaseVerify.Verify(verifier, tablePos), 
			IVisualNovelStopScreenEffectConfigBase_Union.IVisualNovelStopScreenEffectPersistent => IVisualNovelStopScreenEffectPersistentVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
