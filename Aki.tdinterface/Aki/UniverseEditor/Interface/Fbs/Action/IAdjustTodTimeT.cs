namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAdjustTodTimeT
{
	public int Hour { get; set; }

	public int Min { get; set; }

	public bool ShowUi { get; set; }

	public IAdjustTodTimeT()
	{
		Hour = 0;
		Min = 0;
		ShowUi = false;
	}
}
