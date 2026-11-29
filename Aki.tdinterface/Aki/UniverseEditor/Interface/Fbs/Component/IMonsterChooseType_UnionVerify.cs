using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IMonsterChooseType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMonsterChooseType_Union)typeId switch
		{
			IMonsterChooseType_Union.IMonsterChooseType => IMonsterChooseTypeVerify.Verify(verifier, tablePos), 
			IMonsterChooseType_Union.IRandomPoolChoose => IRandomPoolChooseVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
