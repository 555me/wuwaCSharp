namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISystemModuleDataSyncDataT
{
	public ESyncDataSystemType Type { get; set; }

	public ISystemModuleDataSyncDataT()
	{
		Type = ESyncDataSystemType.MotorRacing;
	}
}
