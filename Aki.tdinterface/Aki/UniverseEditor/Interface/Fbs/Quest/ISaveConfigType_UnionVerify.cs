using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class ISaveConfigType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISaveConfigType_Union)typeId switch
		{
			ISaveConfigType_Union.ISaveConfigType => ISaveConfigTypeVerify.Verify(verifier, tablePos), 
			ISaveConfigType_Union.ISaveNew => ISaveNewVerify.Verify(verifier, tablePos), 
			ISaveConfigType_Union.ISavePoint => ISavePointVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
