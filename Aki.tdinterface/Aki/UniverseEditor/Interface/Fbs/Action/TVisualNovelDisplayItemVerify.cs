using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TVisualNovelDisplayItemVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TVisualNovelDisplayItem)typeId switch
		{
			TVisualNovelDisplayItem.IVisualNovelDisplayItemClose => IVisualNovelDisplayItemCloseVerify.Verify(verifier, tablePos), 
			TVisualNovelDisplayItem.IVisualNovelDisplayItemImage => IVisualNovelDisplayItemImageVerify.Verify(verifier, tablePos), 
			TVisualNovelDisplayItem.IVisualNovelDisplayItemPrefab => IVisualNovelDisplayItemPrefabVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
