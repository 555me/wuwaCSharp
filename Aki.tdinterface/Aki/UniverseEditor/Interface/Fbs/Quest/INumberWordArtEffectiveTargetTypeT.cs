namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class INumberWordArtEffectiveTargetTypeT
{
	public EWordArtEffectiveTargetType Type { get; set; }

	public bool ShowUiMotion { get; set; }

	public byte NullMask { get; set; }

	public INumberWordArtEffectiveTargetTypeT()
	{
		Type = EWordArtEffectiveTargetType.Number;
		ShowUiMotion = false;
		NullMask = 0;
	}
}
