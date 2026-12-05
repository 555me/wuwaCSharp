using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class ITwoDimensionItemBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITwoDimensionItemBase_Union)typeId switch
		{
			ITwoDimensionItemBase_Union.ITwoDimensionItemBase => ITwoDimensionItemBaseVerify.Verify(verifier, tablePos), 
			ITwoDimensionItemBase_Union.IMarbleItemLevelBase => IMarbleItemLevelBaseVerify.Verify(verifier, tablePos), 
			ITwoDimensionItemBase_Union.IMarbleCommonItem => IMarbleCommonItemVerify.Verify(verifier, tablePos), 
			ITwoDimensionItemBase_Union.IMarbleSpawnPoint => IMarbleSpawnPointVerify.Verify(verifier, tablePos), 
			ITwoDimensionItemBase_Union.IDangoBrawlObjectBase => IDangoBrawlObjectBaseVerify.Verify(verifier, tablePos), 
			ITwoDimensionItemBase_Union.IDangoBrawlBag => IDangoBrawlBagVerify.Verify(verifier, tablePos), 
			ITwoDimensionItemBase_Union.IDangoBrawlItem => IDangoBrawlItemVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
