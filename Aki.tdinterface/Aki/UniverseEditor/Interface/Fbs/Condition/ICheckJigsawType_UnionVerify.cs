using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class ICheckJigsawType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICheckJigsawType_Union)typeId switch
		{
			ICheckJigsawType_Union.ICheckJigsawType => ICheckJigsawTypeVerify.Verify(verifier, tablePos), 
			ICheckJigsawType_Union.ICheckJigsawItemPlaceIndex => ICheckJigsawItemPlaceIndexVerify.Verify(verifier, tablePos), 
			ICheckJigsawType_Union.ICheckJigsawItemMove => ICheckJigsawItemMoveVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
