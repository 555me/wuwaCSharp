using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITargetEntityType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITargetEntityType_Union)typeId switch
		{
			ITargetEntityType_Union.ITargetEntityType => ITargetEntityTypeVerify.Verify(verifier, tablePos), 
			ITargetEntityType_Union.ITargetEntity => ITargetEntityVerify.Verify(verifier, tablePos), 
			ITargetEntityType_Union.ISelfEntity => ISelfEntityVerify.Verify(verifier, tablePos), 
			ITargetEntityType_Union.ITriggeredEntity => ITriggeredEntityVerify.Verify(verifier, tablePos), 
			ITargetEntityType_Union.IPlayerEntity => IPlayerEntityVerify.Verify(verifier, tablePos), 
			ITargetEntityType_Union.IVehicleEntity => IVehicleEntityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
