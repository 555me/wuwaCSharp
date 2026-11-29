namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFadeBackgroundUiPrefabT
{
	public EFadeBackgroundType Type { get; set; }

	public IFadeBackgroundUiPrefabBlackScreenWhiteTextT PrefabType { get; set; }

	public IFadeBackgroundUiPrefabT()
	{
		Type = EFadeBackgroundType.Spine;
		PrefabType = null;
	}
}
