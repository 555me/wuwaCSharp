using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TPrefabConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPrefabConfig)typeId switch
		{
			TPrefabConfig.IPrefabConfig => IPrefabConfigVerify.Verify(verifier, tablePos), 
			TPrefabConfig.IRandomPrefabConfig => IRandomPrefabConfigVerify.Verify(verifier, tablePos), 
			TPrefabConfig.IRoguePrefabConfig => IRoguePrefabConfigVerify.Verify(verifier, tablePos), 
			TPrefabConfig.IRoleTowerPrefabConfig => IRoleTowerPrefabConfigVerify.Verify(verifier, tablePos), 
			TPrefabConfig.ISlashTowerPrefabConfig => ISlashTowerPrefabConfigVerify.Verify(verifier, tablePos), 
			TPrefabConfig.ITowerDungeonPrefabConfig => ITowerDungeonPrefabConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
