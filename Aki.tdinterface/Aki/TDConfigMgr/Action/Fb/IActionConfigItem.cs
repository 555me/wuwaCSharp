using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActionConfigItem : IActionFunctionalConfigItem
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActionConfigItem Instance;

	public override EOnlineParticipateRule? OnlineParticipateRule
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

	public override bool? IsDetectScreenOccupation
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

	public override bool? IsWithResultOnly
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

	public override bool? IsOperatePlayer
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

	public virtual string CnName => Instance.CnName;

	public static IActionConfigItem Create(Aki.UniverseEditor.Interface.Fbs.Action.IActionConfigItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActionConfigItem
		{
			Instance = instance.Value
		};
	}
}
