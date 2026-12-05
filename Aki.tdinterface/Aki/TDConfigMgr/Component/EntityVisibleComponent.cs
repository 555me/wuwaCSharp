using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class EntityVisibleComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.EntityVisibleComponent? FbInstance;

	protected new EntityVisibleComponent_SetValue? PocoInterface;

	private List<IVisibleConditionGroup> _VisibleConditionsCache;

	private bool _VisibleConditionsInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual bool DelayChange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayChange;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.DelayChange;
		}
		set
		{
			GetOrCreatePoco().DelayChange = value;
		}
	}

	public virtual bool UseFadeEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UseFadeEffect;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.UseFadeEffect;
		}
		set
		{
			GetOrCreatePoco().UseFadeEffect = value;
		}
	}

	public virtual bool? UseCutEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UseCutEffect;
			}
			return PocoInterface?.UseCutEffect;
		}
		set
		{
			GetOrCreatePoco().UseCutEffect = value;
		}
	}

	public virtual bool? UseHolographicEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UseHolographicEffect;
			}
			return PocoInterface?.UseHolographicEffect;
		}
		set
		{
			GetOrCreatePoco().UseHolographicEffect = value;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IVisibleConditionGroup> visibleConditions = FbInstance.VisibleConditions;
				if (visibleConditions != null)
				{
					_VisibleConditionsCache = new List<IVisibleConditionGroup>(visibleConditions.Count);
					for (int i = 0; i < visibleConditions.Count; i++)
					{
						_VisibleConditionsCache.Add(IVisibleConditionGroup.Create(visibleConditions[i]));
					}
				}
			}
			else
			{
				_VisibleConditionsCache = PocoInterface?.VisibleConditions;
			}
			return _VisibleConditionsCache;
		}
		set
		{
			GetOrCreatePoco().VisibleConditions = value;
			_VisibleConditionsInited = false;
		}
	}

	public virtual int? CustomVisibleRange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CustomVisibleRange;
			}
			return PocoInterface?.CustomVisibleRange;
		}
		set
		{
			GetOrCreatePoco().CustomVisibleRange = value;
		}
	}

	public virtual ERuntimePlatformOptions? TargetPlatform
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetPlatform;
			}
			return PocoInterface?.TargetPlatform;
		}
		set
		{
			GetOrCreatePoco().TargetPlatform = value;
		}
	}

	private EntityVisibleComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EntityVisibleComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EntityVisibleComponent_SetValue());
	}

	public static EntityVisibleComponent Create(Aki.TDConfigMgr.Component.Fb.EntityVisibleComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EntityVisibleComponent
		{
			FbInstance = instance
		};
	}

	public static EntityVisibleComponent CreateFromSetValue(EntityVisibleComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EntityVisibleComponent
		{
			PocoInterface = value
		};
	}

	public new EntityVisibleComponent_SetValue ToSetValue()
	{
		return new EntityVisibleComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			DelayChange = DelayChange,
			UseFadeEffect = UseFadeEffect,
			UseCutEffect = UseCutEffect,
			UseHolographicEffect = UseHolographicEffect,
			VisibleConditions = VisibleConditions,
			CustomVisibleRange = CustomVisibleRange,
			TargetPlatform = TargetPlatform
		};
	}
}
