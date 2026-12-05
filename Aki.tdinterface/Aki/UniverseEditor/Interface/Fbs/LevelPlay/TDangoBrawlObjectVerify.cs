using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class TDangoBrawlObjectVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TDangoBrawlObject)typeId switch
		{
			TDangoBrawlObject.IDangoBrawlBag => IDangoBrawlBagVerify.Verify(verifier, tablePos), 
			TDangoBrawlObject.IDangoBrawlItem => IDangoBrawlItemVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
