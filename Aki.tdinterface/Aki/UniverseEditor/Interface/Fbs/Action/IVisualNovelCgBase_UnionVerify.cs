using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IVisualNovelCgBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVisualNovelCgBase_Union)typeId switch
		{
			IVisualNovelCgBase_Union.IVisualNovelCgBase => IVisualNovelCgBaseVerify.Verify(verifier, tablePos), 
			IVisualNovelCgBase_Union.IVisualNovelCgLoadPrefab => IVisualNovelCgLoadPrefabVerify.Verify(verifier, tablePos), 
			IVisualNovelCgBase_Union.IVisualNovelCgLoadImage => IVisualNovelCgLoadImageVerify.Verify(verifier, tablePos), 
			IVisualNovelCgBase_Union.IVisualNovelCgClean => IVisualNovelCgCleanVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
