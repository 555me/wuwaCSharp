namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IReboundTypeT
{
	public EReboundOptionType Type { get; set; }

	public IReboundTypeT()
	{
		Type = EReboundOptionType.ForwardFront;
	}
}
