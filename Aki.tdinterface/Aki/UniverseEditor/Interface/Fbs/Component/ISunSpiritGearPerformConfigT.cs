namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISunSpiritGearPerformConfigT
{
	public ESunSpiritGearPerformType Type { get; set; }

	public ISunSpiritGearPerformConfigT()
	{
		Type = ESunSpiritGearPerformType.ToGearRelativePos;
	}
}
