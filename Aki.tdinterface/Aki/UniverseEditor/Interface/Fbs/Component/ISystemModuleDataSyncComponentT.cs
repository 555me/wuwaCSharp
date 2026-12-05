namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISystemModuleDataSyncComponentT
{
	public bool Disabled { get; set; }

	public ISystemModuleDataSyncMotorRacingT SystemModuleData { get; set; }

	public byte NullMask { get; set; }

	public ISystemModuleDataSyncComponentT()
	{
		Disabled = false;
		SystemModuleData = null;
		NullMask = 0;
	}
}
