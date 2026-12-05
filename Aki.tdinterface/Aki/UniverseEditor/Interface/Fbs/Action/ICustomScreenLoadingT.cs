namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICustomScreenLoadingT
{
	public ECustomScreenType Type { get; set; }

	public ICustomScreenLoadingCyberpunkT LoadingType { get; set; }

	public ICustomScreenLoadingT()
	{
		Type = ECustomScreenType.Spine;
		LoadingType = null;
	}
}
