namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWindSourceBaseT
{
	public EWindSourceType Type { get; set; }

	public IWindSourceBaseT()
	{
		Type = EWindSourceType.Directional;
	}
}
