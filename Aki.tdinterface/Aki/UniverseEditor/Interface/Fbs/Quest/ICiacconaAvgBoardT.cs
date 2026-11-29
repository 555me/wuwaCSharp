namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICiacconaAvgBoardT
{
	public EShowUiType Type { get; set; }

	public int EndingId { get; set; }

	public byte NullMask { get; set; }

	public ICiacconaAvgBoardT()
	{
		Type = EShowUiType.All;
		EndingId = 0;
		NullMask = 0;
	}
}
