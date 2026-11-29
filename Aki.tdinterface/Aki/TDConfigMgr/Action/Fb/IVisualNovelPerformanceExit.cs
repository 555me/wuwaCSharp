using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelPerformanceExit : IVisualNovelPerformanceBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformanceExit Instance;

	private IVisualNovelRoleConfig? _RoleConfigCache;

	private bool _RoleConfigInited;

	public override EVisualNovelPerformanceType Type => (EVisualNovelPerformanceType)Instance.Type;

	public override float? StartTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.StartTime;
		}
	}

	public virtual int WhoId => Instance.WhoId;

	public virtual bool? AllExit
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.AllExit;
		}
	}

	public virtual float? FadeOutTime
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.FadeOutTime;
		}
	}

	public virtual IVisualNovelRoleConfig? RoleConfig
	{
		get
		{
			if (_RoleConfigInited)
			{
				return _RoleConfigCache;
			}
			_RoleConfigInited = true;
			_RoleConfigCache = IVisualNovelRoleConfig.Create(Instance.RoleConfig);
			return _RoleConfigCache;
		}
	}

	public static IVisualNovelPerformanceExit Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformanceExit? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelPerformanceExit
		{
			Instance = instance.Value
		};
	}
}
