using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAvgPlayRoleActionItem
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAvgPlayRoleActionItem Instance;

	public virtual EAvgPlayRoleActionType ActionType => (EAvgPlayRoleActionType)Instance.ActionType;

	public virtual int RoleId => Instance.RoleId;

	public virtual EAvgRolePosition? PositionConfig
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EAvgRolePosition)Instance.PositionConfig;
		}
	}

	public virtual EAvgRoleAnimationType AnimationType => (EAvgRoleAnimationType)Instance.AnimationType;

	public virtual bool? IsAnimationLoop
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsAnimationLoop;
		}
	}

	public virtual EAvgVisualEffect? VisualEffect
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return (EAvgVisualEffect)Instance.VisualEffect;
		}
	}

	public static IAvgPlayRoleActionItem Create(Aki.UniverseEditor.Interface.Fbs.Action.IAvgPlayRoleActionItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAvgPlayRoleActionItem
		{
			Instance = instance.Value
		};
	}
}
