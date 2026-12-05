namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IReignsSetPropertyVisibleT
{
	public int PropertyId { get; set; }

	public bool IsVisible { get; set; }

	public IReignsSetPropertyVisibleT()
	{
		PropertyId = 0;
		IsVisible = false;
	}
}
