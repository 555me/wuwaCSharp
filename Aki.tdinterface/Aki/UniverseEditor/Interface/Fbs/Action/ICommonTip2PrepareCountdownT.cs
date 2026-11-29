namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonTip2PrepareCountdownT
{
	public ECommonTip2Type Type { get; set; }

	public int CountDownNum { get; set; }

	public string TidCountDownTxt { get; set; }

	public ECountDownUiStyle UiStyle { get; set; }

	public bool IsBlockPlayer { get; set; }

	public byte NullMask { get; set; }

	public ICommonTip2PrepareCountdownT()
	{
		Type = ECommonTip2Type.PrepareCountdown;
		CountDownNum = 0;
		TidCountDownTxt = null;
		UiStyle = ECountDownUiStyle.Common;
		IsBlockPlayer = false;
		NullMask = 0;
	}
}
