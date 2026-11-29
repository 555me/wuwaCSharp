using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IVisualNovelBackgroundBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVisualNovelBackgroundBase_Union)typeId switch
		{
			IVisualNovelBackgroundBase_Union.IVisualNovelBackgroundBase => IVisualNovelBackgroundBaseVerify.Verify(verifier, tablePos), 
			IVisualNovelBackgroundBase_Union.IVisualNovelBackgroundLoad => IVisualNovelBackgroundLoadVerify.Verify(verifier, tablePos), 
			IVisualNovelBackgroundBase_Union.IVisualNovelBackgroundClean => IVisualNovelBackgroundCleanVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
