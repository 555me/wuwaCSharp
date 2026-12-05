using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ISpawnMonsterPreConditonType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISpawnMonsterPreConditonType_Union)typeId switch
		{
			ISpawnMonsterPreConditonType_Union.ISpawnMonsterPreConditonType => ISpawnMonsterPreConditonTypeVerify.Verify(verifier, tablePos), 
			ISpawnMonsterPreConditonType_Union.ISpawnMonsterPreDependOnPreceding => ISpawnMonsterPreDependOnPrecedingVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
