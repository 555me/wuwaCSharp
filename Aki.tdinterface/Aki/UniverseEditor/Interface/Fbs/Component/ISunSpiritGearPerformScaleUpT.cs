namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISunSpiritGearPerformScaleUpT
{
	public ESunSpiritGearPerformType Type { get; set; }

	public float Scale { get; set; }

	public IScaleUpSpiritPerformConfigT ScaleUpPerformConfig { get; set; }

	public ISunSpiritGearPerformScaleUpT()
	{
		Type = ESunSpiritGearPerformType.ToGearRelativePos;
		Scale = 0f;
		ScaleUpPerformConfig = null;
	}
}
