namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBaseTimeT
{
	public int Hour { get; set; }

	public int Minute { get; set; }

	public IBaseTimeT()
	{
		Hour = 0;
		Minute = 0;
	}
}
