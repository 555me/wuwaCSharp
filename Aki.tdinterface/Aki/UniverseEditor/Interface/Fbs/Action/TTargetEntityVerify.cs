using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TTargetEntityVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTargetEntity)typeId switch
		{
			TTargetEntity.IPlayerEntity => IPlayerEntityVerify.Verify(verifier, tablePos), 
			TTargetEntity.ISelfEntity => ISelfEntityVerify.Verify(verifier, tablePos), 
			TTargetEntity.ITargetEntity => ITargetEntityVerify.Verify(verifier, tablePos), 
			TTargetEntity.ITriggeredEntity => ITriggeredEntityVerify.Verify(verifier, tablePos), 
			TTargetEntity.IVehicleEntity => IVehicleEntityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
