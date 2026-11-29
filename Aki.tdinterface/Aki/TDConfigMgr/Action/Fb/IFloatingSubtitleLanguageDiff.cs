using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFloatingSubtitleLanguageDiff : IPreprocessOperationConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFloatingSubtitleLanguageDiff Instance;

	public override EPreprocessOperation Type => (EPreprocessOperation)Instance.Type;

	public static IFloatingSubtitleLanguageDiff Create(Aki.UniverseEditor.Interface.Fbs.Action.IFloatingSubtitleLanguageDiff? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFloatingSubtitleLanguageDiff
		{
			Instance = instance.Value
		};
	}
}
