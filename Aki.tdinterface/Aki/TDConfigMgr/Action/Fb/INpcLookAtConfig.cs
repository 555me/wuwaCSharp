using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INpcLookAtConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INpcLookAtConfig Instance;

	private Aki.TDConfigMgr.Action.INpcLookAtTypeBase _TargetCache;

	private bool _TargetInited;

	public virtual Aki.TDConfigMgr.Action.INpcLookAtTypeBase Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ActionReadHelper.ReadINpcLookAtConfig_Target(Instance);
			return _TargetCache;
		}
	}

	public virtual bool? IsKeepOverAngle
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsKeepOverAngle;
		}
	}

	public virtual float MaxDistance => Instance.MaxDistance;

	public virtual float MaxAngle => Instance.MaxAngle;

	public static INpcLookAtConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.INpcLookAtConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcLookAtConfig
		{
			Instance = instance.Value
		};
	}
}
