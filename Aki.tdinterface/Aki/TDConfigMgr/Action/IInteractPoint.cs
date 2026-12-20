using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInteractPoint
{
	protected Aki.TDConfigMgr.Action.Fb.IInteractPoint? FbInstance;

	protected IInteractPoint_SetValue? PocoInterface;

	private IDragInteractPointInteraction _InteractionConfigCache;

	private bool _InteractionConfigInited;

	public virtual int Tag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Tag;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Tag;
		}
		set
		{
			GetOrCreatePoco().Tag = value;
		}
	}

	public virtual List<IInteractEffect> InteractEffects
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InteractEffects;
			}
			return PocoInterface?.InteractEffects;
		}
		set
		{
			GetOrCreatePoco().InteractEffects = value;
		}
	}

	public virtual bool IsValidPoint
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsValidPoint;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsValidPoint;
		}
		set
		{
			GetOrCreatePoco().IsValidPoint = value;
		}
	}

	public virtual float? ProtectTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ProtectTime;
			}
			return PocoInterface?.ProtectTime;
		}
		set
		{
			GetOrCreatePoco().ProtectTime = value;
		}
	}

	public virtual bool? CancelRaycast
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CancelRaycast;
			}
			return PocoInterface?.CancelRaycast;
		}
		set
		{
			GetOrCreatePoco().CancelRaycast = value;
		}
	}

	public virtual IDragInteractPointInteraction? InteractionConfig
	{
		get
		{
			if (_InteractionConfigInited)
			{
				return _InteractionConfigCache;
			}
			_InteractionConfigInited = true;
			if (FbInstance != null)
			{
				_InteractionConfigCache = IDragInteractPointInteraction.Create(FbInstance.InteractionConfig);
			}
			else
			{
				_InteractionConfigCache = PocoInterface?.InteractionConfig;
			}
			return _InteractionConfigCache;
		}
		set
		{
			GetOrCreatePoco().InteractionConfig = value;
			_InteractionConfigInited = false;
		}
	}

	public virtual bool? IsResetObjectAfterInteract
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsResetObjectAfterInteract;
			}
			return PocoInterface?.IsResetObjectAfterInteract;
		}
		set
		{
			GetOrCreatePoco().IsResetObjectAfterInteract = value;
		}
	}

	private IInteractPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IInteractPoint_SetValue());
	}

	public static IInteractPoint Create(Aki.TDConfigMgr.Action.Fb.IInteractPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractPoint
		{
			FbInstance = instance
		};
	}

	public static IInteractPoint CreateFromSetValue(IInteractPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractPoint
		{
			PocoInterface = value
		};
	}

	public IInteractPoint_SetValue ToSetValue()
	{
		return new IInteractPoint_SetValue
		{
			Tag = Tag,
			InteractEffects = InteractEffects,
			IsValidPoint = IsValidPoint,
			ProtectTime = ProtectTime,
			CancelRaycast = CancelRaycast,
			InteractionConfig = InteractionConfig,
			IsResetObjectAfterInteract = IsResetObjectAfterInteract
		};
	}
}
