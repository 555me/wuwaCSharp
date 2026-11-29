using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelPerformanceEnter : IVisualNovelPerformanceBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformanceEnter Instance;

	private IVisualNovelPortraitTransform? _TransformCache;

	private bool _TransformInited;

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

	public virtual IVisualNovelPortraitTransform? Transform
	{
		get
		{
			if (_TransformInited)
			{
				return _TransformCache;
			}
			_TransformInited = true;
			_TransformCache = IVisualNovelPortraitTransform.Create(Instance.Transform);
			return _TransformCache;
		}
	}

	public virtual float? FadeInTime
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.FadeInTime;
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

	public static IVisualNovelPerformanceEnter Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformanceEnter? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelPerformanceEnter
		{
			Instance = instance.Value
		};
	}
}
