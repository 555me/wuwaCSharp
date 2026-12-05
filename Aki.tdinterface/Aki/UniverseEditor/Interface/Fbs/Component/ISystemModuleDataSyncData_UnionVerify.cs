using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ISystemModuleDataSyncData_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISystemModuleDataSyncData_Union)typeId switch
		{
			ISystemModuleDataSyncData_Union.ISystemModuleDataSyncData => ISystemModuleDataSyncDataVerify.Verify(verifier, tablePos), 
			ISystemModuleDataSyncData_Union.ISystemModuleDataSyncMotorRacing => ISystemModuleDataSyncMotorRacingVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
