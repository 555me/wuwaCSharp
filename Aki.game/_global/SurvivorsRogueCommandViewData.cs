using CSharpScript.Game.Ui;

public class SurvivorsRogueCommandViewData : IViewOpenParamMultipleView
{
	public int CommandIncId { get; }

	public bool IsMultipleView { get; set; }

	public SurvivorsRogueCommandViewData(int commandIncId, bool isMultipleView = false)
	{
		CommandIncId = commandIncId;
		IsMultipleView = isMultipleView;
	}
}
