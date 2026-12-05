namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICustomScreenTypeBaseT
{
	public ECustomScreenType Type { get; set; }

	public ICustomScreenTypeBaseT()
	{
		Type = ECustomScreenType.Spine;
	}
}
