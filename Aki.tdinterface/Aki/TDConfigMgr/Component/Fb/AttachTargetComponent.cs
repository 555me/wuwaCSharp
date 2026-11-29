using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class AttachTargetComponent : IComponentBase
{
	private IAttachTargetComponent Instance;

	private Aki.TDConfigMgr.Component.IAttachTarget _AttachTargetCache;

	private bool _AttachTargetInited;

	private Aki.TDConfigMgr.Component.IAttachTiming _AttachTimingCache;

	private bool _AttachTimingInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual Aki.TDConfigMgr.Component.IAttachTarget AttachTarget
	{
		get
		{
			if (_AttachTargetInited)
			{
				return _AttachTargetCache;
			}
			_AttachTargetInited = true;
			_AttachTargetCache = ComponentReadHelper.ReadAttachTargetComponent_AttachTarget(Instance);
			return _AttachTargetCache;
		}
	}

	public virtual EAttachRuleType? PosRule
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return (EAttachRuleType)Instance.PosRule;
		}
	}

	public virtual EAttachRuleType? RotRule
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return (EAttachRuleType)Instance.RotRule;
		}
	}

	public virtual Aki.TDConfigMgr.Component.IAttachTiming AttachTiming
	{
		get
		{
			if (_AttachTimingInited)
			{
				return _AttachTimingCache;
			}
			_AttachTimingInited = true;
			_AttachTimingCache = ComponentReadHelper.ReadAttachTargetComponent_AttachTiming(Instance);
			return _AttachTimingCache;
		}
	}

	public static AttachTargetComponent Create(IAttachTargetComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AttachTargetComponent
		{
			Instance = instance.Value
		};
	}
}
