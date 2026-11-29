namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrackEffectTypeT
{
	public ETrackEffectType Type { get; set; }

	public ITrackEffectTypeT()
	{
		Type = ETrackEffectType.AutoChange;
	}
}
