using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TWuWaGoEntityDataVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TWuWaGoEntityData)typeId switch
		{
			TWuWaGoEntityData.IWuWaGoBowTrap => IWuWaGoBowTrapVerify.Verify(verifier, tablePos), 
			TWuWaGoEntityData.IWuWaGoEndGrid => IWuWaGoEndGridVerify.Verify(verifier, tablePos), 
			TWuWaGoEntityData.IWuWaGoGear => IWuWaGoGearVerify.Verify(verifier, tablePos), 
			TWuWaGoEntityData.IWuWaGoLevelCenter => IWuWaGoLevelCenterVerify.Verify(verifier, tablePos), 
			TWuWaGoEntityData.IWuWaGoMovableFloor => IWuWaGoMovableFloorVerify.Verify(verifier, tablePos), 
			TWuWaGoEntityData.IWuWaGoPressureTrigger => IWuWaGoPressureTriggerVerify.Verify(verifier, tablePos), 
			TWuWaGoEntityData.IWuWaGoPullRod => IWuWaGoPullRodVerify.Verify(verifier, tablePos), 
			TWuWaGoEntityData.IWuWaGoSaveGrid => IWuWaGoSaveGridVerify.Verify(verifier, tablePos), 
			TWuWaGoEntityData.IWuWaGoSpikeTrap => IWuWaGoSpikeTrapVerify.Verify(verifier, tablePos), 
			TWuWaGoEntityData.IWuWaGoStartGrid => IWuWaGoStartGridVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
