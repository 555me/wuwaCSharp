namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFloatingSubtitleLanguageDiffT
{
	public EPreprocessOperation Type { get; set; }

	public IFloatingSubtitleLanguageDiffT()
	{
		Type = EPreprocessOperation.FloatingSubtitleLanguageDiff;
	}
}
