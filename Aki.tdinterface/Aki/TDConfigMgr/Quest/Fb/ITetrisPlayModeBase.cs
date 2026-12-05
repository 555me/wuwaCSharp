using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITetrisPlayModeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITetrisPlayModeBase Instance;

	public virtual ETetrisPlayMode Type => (ETetrisPlayMode)Instance.Type;

	public static ITetrisPlayModeBase Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITetrisPlayModeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITetrisPlayModeBase
		{
			Instance = instance.Value
		};
	}
}
