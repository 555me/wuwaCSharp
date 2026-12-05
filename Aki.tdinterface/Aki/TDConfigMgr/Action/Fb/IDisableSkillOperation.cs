using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDisableSkillOperation : ISkillOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDisableSkillOperation Instance;

	public override ESkillOperationType Type => (ESkillOperationType)Instance.Type;

	public virtual EDisplayModeInSkillOp? DisplayMode
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EDisplayModeInSkillOp)Instance.DisplayMode;
		}
	}

	public virtual bool? DisableSkillWheel
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.DisableSkillWheel;
		}
	}

	public static IDisableSkillOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.IDisableSkillOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDisableSkillOperation
		{
			Instance = instance.Value
		};
	}
}
