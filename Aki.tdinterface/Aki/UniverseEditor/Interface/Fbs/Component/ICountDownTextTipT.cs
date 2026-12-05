namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICountDownTextTipT
{
	public ETrampleTipType Type { get; set; }

	public string TidCountDownTip { get; set; }

	public ICountDownTextTipT()
	{
		Type = ETrampleTipType.CountDownTextTip;
		TidCountDownTip = null;
	}
}
