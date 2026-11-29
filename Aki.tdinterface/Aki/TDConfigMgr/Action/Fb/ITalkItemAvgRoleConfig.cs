using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkItemAvgRoleConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemAvgRoleConfig Instance;

	public virtual EAvgVisualEffect? VisualEffect
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EAvgVisualEffect)Instance.VisualEffect;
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

	public static ITalkItemAvgRoleConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemAvgRoleConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkItemAvgRoleConfig
		{
			Instance = instance.Value
		};
	}
}
