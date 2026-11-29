namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IMowBuffDistributeT
{
	public EShowUiType Type { get; set; }

	public int BoardId { get; set; }

	public IMowBuffDistributeT()
	{
		Type = EShowUiType.All;
		BoardId = 0;
	}
}
