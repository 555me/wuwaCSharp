namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRenderFlagT
{
	public ERenderFlagType Type { get; set; }

	public bool Enable { get; set; }

	public IRenderFlagT()
	{
		Type = ERenderFlagType.Fog;
		Enable = false;
	}
}
