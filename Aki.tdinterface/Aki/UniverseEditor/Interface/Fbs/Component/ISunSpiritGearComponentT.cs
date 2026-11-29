namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISunSpiritGearComponentT
{
	public bool Disabled { get; set; }

	public TSunSpiritGearPerformConfigUnion PerformConfig { get; set; }

	public byte NullMask { get; set; }

	public ISunSpiritGearComponentT()
	{
		Disabled = false;
		PerformConfig = null;
		NullMask = 0;
	}
}
