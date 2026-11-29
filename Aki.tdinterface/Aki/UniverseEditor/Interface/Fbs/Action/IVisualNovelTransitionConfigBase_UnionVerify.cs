using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IVisualNovelTransitionConfigBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVisualNovelTransitionConfigBase_Union)typeId switch
		{
			IVisualNovelTransitionConfigBase_Union.IVisualNovelTransitionConfigBase => IVisualNovelTransitionConfigBaseVerify.Verify(verifier, tablePos), 
			IVisualNovelTransitionConfigBase_Union.IVisualNovelTransitionLocation => IVisualNovelTransitionLocationVerify.Verify(verifier, tablePos), 
			IVisualNovelTransitionConfigBase_Union.IVisualNovelTransitionTime => IVisualNovelTransitionTimeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
