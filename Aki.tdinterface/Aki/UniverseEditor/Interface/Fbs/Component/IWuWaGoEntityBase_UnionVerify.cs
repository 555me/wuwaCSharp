using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IWuWaGoEntityBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IWuWaGoEntityBase_Union)typeId switch
		{
			IWuWaGoEntityBase_Union.IWuWaGoEntityBase => IWuWaGoEntityBaseVerify.Verify(verifier, tablePos), 
			IWuWaGoEntityBase_Union.IWuWaGoLevelCenter => IWuWaGoLevelCenterVerify.Verify(verifier, tablePos), 
			IWuWaGoEntityBase_Union.IWuWaGoMovableFloor => IWuWaGoMovableFloorVerify.Verify(verifier, tablePos), 
			IWuWaGoEntityBase_Union.IWuWaGoPullRod => IWuWaGoPullRodVerify.Verify(verifier, tablePos), 
			IWuWaGoEntityBase_Union.IWuWaGoPressureTrigger => IWuWaGoPressureTriggerVerify.Verify(verifier, tablePos), 
			IWuWaGoEntityBase_Union.IWuWaGoGear => IWuWaGoGearVerify.Verify(verifier, tablePos), 
			IWuWaGoEntityBase_Union.IWuWaGoSpikeTrap => IWuWaGoSpikeTrapVerify.Verify(verifier, tablePos), 
			IWuWaGoEntityBase_Union.IWuWaGoBowTrap => IWuWaGoBowTrapVerify.Verify(verifier, tablePos), 
			IWuWaGoEntityBase_Union.IWuWaGoSaveGrid => IWuWaGoSaveGridVerify.Verify(verifier, tablePos), 
			IWuWaGoEntityBase_Union.IWuWaGoEndGrid => IWuWaGoEndGridVerify.Verify(verifier, tablePos), 
			IWuWaGoEntityBase_Union.IWuWaGoStartGrid => IWuWaGoStartGridVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
