using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IPointChooseType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPointChooseType_Union)typeId switch
		{
			IPointChooseType_Union.IPointChooseType => IPointChooseTypeVerify.Verify(verifier, tablePos), 
			IPointChooseType_Union.ISpawnMonsterPoint => ISpawnMonsterPointVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
