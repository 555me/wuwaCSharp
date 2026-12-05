using CSharpScript.Game.Ui;

public class KingShipLoadingView : UiViewBase
{
	public KingShipLoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStart()
	{
		UiViewSequence?.AddSequenceFinishEvent("Start", (string _) =>
		{
			UiManager.Instance.OpenView(EUiViewName.KingShipMainView, OpenParam);
			UiViewSequence?.PlaySequence("Close01");
		});
		UiViewSequence?.AddSequenceFinishEvent("Close01", (string _) =>
		{
			CloseMe();
		});
	}
}
