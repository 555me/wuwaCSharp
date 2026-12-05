namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISummonEntityTypeT
{
	public ESummonEntityType Type { get; set; }

	public ISummonEntityTypeT()
	{
		Type = ESummonEntityType.Vehicle;
	}
}
