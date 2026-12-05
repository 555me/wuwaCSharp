using Aki.Protocol;
using CSharpScript.Game.Ui;

public class SurvivorsRogueSettleExternalView : SurvivorsRogueSettleBaseView
{
	public SurvivorsRogueSettleExternalView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnClickBtnReturnMain()
	{
		CloseMe();
	}

	protected override ResultView? GetViewInfo()
	{
		object? openParam = OpenParam;
		return (ResultView?)((openParam is ResultView) ? openParam : null);
	}
}
