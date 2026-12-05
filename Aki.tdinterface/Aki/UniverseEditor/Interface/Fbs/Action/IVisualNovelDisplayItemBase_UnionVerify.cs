using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IVisualNovelDisplayItemBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVisualNovelDisplayItemBase_Union)typeId switch
		{
			IVisualNovelDisplayItemBase_Union.IVisualNovelDisplayItemBase => IVisualNovelDisplayItemBaseVerify.Verify(verifier, tablePos), 
			IVisualNovelDisplayItemBase_Union.IVisualNovelDisplayItemImage => IVisualNovelDisplayItemImageVerify.Verify(verifier, tablePos), 
			IVisualNovelDisplayItemBase_Union.IVisualNovelDisplayItemPrefab => IVisualNovelDisplayItemPrefabVerify.Verify(verifier, tablePos), 
			IVisualNovelDisplayItemBase_Union.IVisualNovelDisplayItemClose => IVisualNovelDisplayItemCloseVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
