using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TVisualNovelCgVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TVisualNovelCg)typeId switch
		{
			TVisualNovelCg.IVisualNovelCgClean => IVisualNovelCgCleanVerify.Verify(verifier, tablePos), 
			TVisualNovelCg.IVisualNovelCgLoadImage => IVisualNovelCgLoadImageVerify.Verify(verifier, tablePos), 
			TVisualNovelCg.IVisualNovelCgLoadPrefab => IVisualNovelCgLoadPrefabVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
