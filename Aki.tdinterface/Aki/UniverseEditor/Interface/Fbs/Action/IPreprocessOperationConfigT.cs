namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPreprocessOperationConfigT
{
	public EPreprocessOperation Type { get; set; }

	public IPreprocessOperationConfigT()
	{
		Type = EPreprocessOperation.FloatingSubtitleLanguageDiff;
	}
}
