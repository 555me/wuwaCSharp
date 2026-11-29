namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IWordArtConfigT
{
	public INumberWordArtEffectiveTargetTypeT EffectiveTarget { get; set; }

	public IWordArtDefaultResourceTypeT Resource { get; set; }

	public IWordArtConfigT()
	{
		EffectiveTarget = null;
		Resource = null;
	}
}
