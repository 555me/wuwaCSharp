using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TVisualNovelBackgroundVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TVisualNovelBackground)typeId switch
		{
			TVisualNovelBackground.IVisualNovelBackgroundClean => IVisualNovelBackgroundCleanVerify.Verify(verifier, tablePos), 
			TVisualNovelBackground.IVisualNovelBackgroundLoad => IVisualNovelBackgroundLoadVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
