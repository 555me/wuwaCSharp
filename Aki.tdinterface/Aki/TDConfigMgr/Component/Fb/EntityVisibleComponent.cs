using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class EntityVisibleComponent : IComponentBase
{
	private IEntityVisibleComponent Instance;

	private List<IVisibleConditionGroup> _VisibleConditionsCache;

	private bool _VisibleConditionsInited;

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

	public virtual bool DelayChange => Instance.DelayChange;

	public virtual bool UseFadeEffect => Instance.UseFadeEffect;

	public virtual bool? UseCutEffect
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.UseCutEffect;
		}
	}

	public virtual bool? UseHolographicEffect
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.UseHolographicEffect;
		}
	}

	public virtual List<IVisibleConditionGroup> VisibleConditions
	{
		get
		{
			if (_VisibleConditionsInited)
			{
				return _VisibleConditionsCache;
			}
			_VisibleConditionsInited = true;
			int visibleConditionsLength = Instance.VisibleConditionsLength;
			_VisibleConditionsCache = new List<IVisibleConditionGroup>(visibleConditionsLength);
			for (int i = 0; i < visibleConditionsLength; i++)
			{
				_VisibleConditionsCache.Add(IVisibleConditionGroup.Create(Instance.VisibleConditions(i)));
			}
			return _VisibleConditionsCache;
		}
	}

	public virtual int? CustomVisibleRange
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.CustomVisibleRange;
		}
	}

	public virtual ERuntimePlatformOptions? TargetPlatform
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return (ERuntimePlatformOptions)Instance.TargetPlatform;
		}
	}

	public static EntityVisibleComponent Create(IEntityVisibleComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EntityVisibleComponent
		{
			Instance = instance.Value
		};
	}
}
