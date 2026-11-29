namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICustomScreenSpineT
{
	public ECustomScreenType Type { get; set; }

	public int SpineId { get; set; }

	public ICustomScreenSpineT()
	{
		Type = ECustomScreenType.Spine;
		SpineId = 0;
	}
}
