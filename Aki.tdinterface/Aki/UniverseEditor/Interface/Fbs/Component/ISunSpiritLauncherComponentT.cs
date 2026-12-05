namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISunSpiritLauncherComponentT
{
	public bool Disabled { get; set; }

	public int AreaId { get; set; }

	public int NeedsCount { get; set; }

	public int SunSpiritGearId { get; set; }

	public byte NullMask { get; set; }

	public ISunSpiritLauncherComponentT()
	{
		Disabled = false;
		AreaId = 0;
		NeedsCount = 0;
		SunSpiritGearId = 0;
		NullMask = 0;
	}
}
