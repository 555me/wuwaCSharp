using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ICreatePrefabConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICreatePrefabConfig_Union)typeId switch
		{
			ICreatePrefabConfig_Union.ICreatePrefabConfig => ICreatePrefabConfigVerify.Verify(verifier, tablePos), 
			ICreatePrefabConfig_Union.IPrefabConfig => IPrefabConfigVerify.Verify(verifier, tablePos), 
			ICreatePrefabConfig_Union.IRandomPrefabConfig => IRandomPrefabConfigVerify.Verify(verifier, tablePos), 
			ICreatePrefabConfig_Union.ITowerDungeonPrefabConfig => ITowerDungeonPrefabConfigVerify.Verify(verifier, tablePos), 
			ICreatePrefabConfig_Union.IRoguePrefabConfig => IRoguePrefabConfigVerify.Verify(verifier, tablePos), 
			ICreatePrefabConfig_Union.ISlashTowerPrefabConfig => ISlashTowerPrefabConfigVerify.Verify(verifier, tablePos), 
			ICreatePrefabConfig_Union.IRoleTowerPrefabConfig => IRoleTowerPrefabConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
