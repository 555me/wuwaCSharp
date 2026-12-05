using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActionFunctionalConfigItem
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActionFunctionalConfigItem Instance;

	public virtual EOnlineParticipateRule? OnlineParticipateRule
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EOnlineParticipateRule)Instance.OnlineParticipateRule;
		}
	}

	public virtual bool? IsDetectScreenOccupation
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsDetectScreenOccupation;
		}
	}

	public virtual bool? IsWithResultOnly
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.IsWithResultOnly;
		}
	}

	public virtual bool? IsOperatePlayer
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.IsOperatePlayer;
		}
	}

	public static IActionFunctionalConfigItem Create(Aki.UniverseEditor.Interface.Fbs.Action.IActionFunctionalConfigItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActionFunctionalConfigItem
		{
			Instance = instance.Value
		};
	}
}
