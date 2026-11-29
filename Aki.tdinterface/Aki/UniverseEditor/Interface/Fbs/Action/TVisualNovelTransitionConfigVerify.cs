using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TVisualNovelTransitionConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TVisualNovelTransitionConfig)typeId switch
		{
			TVisualNovelTransitionConfig.IVisualNovelTransitionLocation => IVisualNovelTransitionLocationVerify.Verify(verifier, tablePos), 
			TVisualNovelTransitionConfig.IVisualNovelTransitionTime => IVisualNovelTransitionTimeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
