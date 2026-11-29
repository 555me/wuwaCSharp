namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFadeBackgroundUiPrefabBlackScreenWhiteTextT
{
	public EFadeBackgroundUiPrefabType Type { get; set; }

	public EBlackScreenWhiteTextStartAnimName StartAnimName { get; set; }

	public string Text { get; set; }

	public string AudioEvent { get; set; }

	public IFadeBackgroundUiPrefabBlackScreenWhiteTextT()
	{
		Type = EFadeBackgroundUiPrefabType.BlackScreenWhiteText;
		StartAnimName = EBlackScreenWhiteTextStartAnimName.Start01;
		Text = null;
		AudioEvent = null;
	}
}
