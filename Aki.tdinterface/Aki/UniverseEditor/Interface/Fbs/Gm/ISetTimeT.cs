namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class ISetTimeT
{
	public EGmCommand Type { get; set; }

	public int Hour { get; set; }

	public int Minute { get; set; }

	public bool ShowUi { get; set; }

	public ISetTimeT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		Hour = 0;
		Minute = 0;
		ShowUi = false;
	}
}
