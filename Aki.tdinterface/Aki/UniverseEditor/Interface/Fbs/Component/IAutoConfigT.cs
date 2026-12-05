namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAutoConfigT
{
	public bool IsCircle { get; set; }

	public int Interval { get; set; }

	public IAutoConfigT()
	{
		IsCircle = false;
		Interval = 0;
	}
}
