namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMechaTrackCountDownTipT
{
	public ETrampleTipType Type { get; set; }

	public string TidCountDownTip { get; set; }

	public IMechaTrackCountDownTipT()
	{
		Type = ETrampleTipType.CountDownTextTip;
		TidCountDownTip = null;
	}
}
