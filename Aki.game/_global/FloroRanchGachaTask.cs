using Aki.Protocol;
using CSharpScript.Game.Ui;

public class FloroRanchGachaTask : FloroRanchDailyTaskBase
{
	private readonly FloroRanchGacha GachaData;

	public FloroRanchGachaTask(FloroRanchGacha data)
	{
		GachaData = data;
	}

	protected override void OnExecute()
	{
		FloroRanchCardSelectViewParam floroRanchCardSelectViewParam = new FloroRanchCardSelectViewParam
		{
			GachaData = GachaData,
			CloseCallback = () =>
			{
				Complete();
			}
		};
		FloroRanchGamePlayModel.Instance.OpenAndRecordView(EUiViewName.FloroRanchCardSelectView, floroRanchCardSelectViewParam);
	}
}
