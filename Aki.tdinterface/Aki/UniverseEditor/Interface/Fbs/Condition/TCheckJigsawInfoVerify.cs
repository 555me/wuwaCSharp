using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class TCheckJigsawInfoVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCheckJigsawInfo)typeId switch
		{
			TCheckJigsawInfo.ICheckJigsawItemMove => ICheckJigsawItemMoveVerify.Verify(verifier, tablePos), 
			TCheckJigsawInfo.ICheckJigsawItemPlaceIndex => ICheckJigsawItemPlaceIndexVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
