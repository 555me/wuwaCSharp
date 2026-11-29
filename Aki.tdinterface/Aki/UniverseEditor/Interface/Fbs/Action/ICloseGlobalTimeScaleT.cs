namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICloseGlobalTimeScaleT
{
	public ESetTimeScaleType Type { get; set; }

	public ETimeScaleCloseSource TimeScaleCloseSource { get; set; }

	public byte NullMask { get; set; }

	public ICloseGlobalTimeScaleT()
	{
		Type = ESetTimeScaleType.Open;
		TimeScaleCloseSource = ETimeScaleCloseSource.All;
		NullMask = 0;
	}
}
