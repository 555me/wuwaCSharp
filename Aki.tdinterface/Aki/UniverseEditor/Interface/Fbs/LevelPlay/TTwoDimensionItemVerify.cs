using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class TTwoDimensionItemVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTwoDimensionItem)typeId switch
		{
			TTwoDimensionItem.IDangoBrawlBag => IDangoBrawlBagVerify.Verify(verifier, tablePos), 
			TTwoDimensionItem.IDangoBrawlItem => IDangoBrawlItemVerify.Verify(verifier, tablePos), 
			TTwoDimensionItem.IMarbleCommonItem => IMarbleCommonItemVerify.Verify(verifier, tablePos), 
			TTwoDimensionItem.IMarbleSpawnPoint => IMarbleSpawnPointVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
