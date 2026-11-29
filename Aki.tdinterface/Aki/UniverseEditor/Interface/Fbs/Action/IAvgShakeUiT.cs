namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAvgShakeUiT
{
	public EAvgShakeUiIntensity Intensity { get; set; }

	public int RepeatCount { get; set; }

	public IAvgShakeUiT()
	{
		Intensity = EAvgShakeUiIntensity.Weak;
		RepeatCount = 0;
	}
}
