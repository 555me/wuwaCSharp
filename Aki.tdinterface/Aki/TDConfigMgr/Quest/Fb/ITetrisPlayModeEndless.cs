using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITetrisPlayModeEndless : ITetrisPlayModeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITetrisPlayModeEndless Instance;

	public override ETetrisPlayMode Type => (ETetrisPlayMode)Instance.Type;

	public virtual int? SpeedLevel
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.SpeedLevel;
		}
	}

	public static ITetrisPlayModeEndless Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITetrisPlayModeEndless? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITetrisPlayModeEndless
		{
			Instance = instance.Value
		};
	}
}
