using Aki.Protocol;
using CSharpScript.Game.Ui;

public class FloroRanchRandomEventTask : FloroRanchDailyTaskBase
{
	private readonly FloroRanchPlayEvent EventData;

	public FloroRanchRandomEventTask(FloroRanchPlayEvent data)
	{
		EventData = data;
	}

	protected override void OnExecute()
	{
		FloroRanchRandomEventViewParam floroRanchRandomEventViewParam = new FloroRanchRandomEventViewParam
		{
			EventData = EventData,
			CloseCallback = () =>
			{
				Complete();
			}
		};
		FloroRanchGamePlayModel.Instance.OpenAndRecordView(EUiViewName.FloroRanchRandomEventView, floroRanchRandomEventViewParam);
	}
}
