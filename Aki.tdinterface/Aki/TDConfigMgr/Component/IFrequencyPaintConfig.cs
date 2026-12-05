using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFrequencyPaintConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IFrequencyPaintConfig? FbInstance;

	protected IFrequencyPaintConfig_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo> _SuccessActionsCache;

	private bool _SuccessActionsInited;

	public virtual string EntityState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EntityState;
		}
		set
		{
			GetOrCreatePoco().EntityState = value;
		}
	}

	public virtual IFrequencyPaintLineBase LineType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LineType;
			}
			return PocoInterface?.LineType;
		}
		set
		{
			GetOrCreatePoco().LineType = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo> SuccessActions
	{
		get
		{
			if (_SuccessActionsInited)
			{
				return _SuccessActionsCache;
			}
			_SuccessActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> successActions = FbInstance.SuccessActions;
				if (successActions != null)
				{
					_SuccessActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(successActions.Count);
					for (int i = 0; i < successActions.Count; i++)
					{
						_SuccessActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(successActions[i]));
					}
				}
			}
			else
			{
				_SuccessActionsCache = PocoInterface?.SuccessActions;
			}
			return _SuccessActionsCache;
		}
		set
		{
			GetOrCreatePoco().SuccessActions = value;
			_SuccessActionsInited = false;
		}
	}

	private IFrequencyPaintConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFrequencyPaintConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFrequencyPaintConfig_SetValue());
	}

	public static IFrequencyPaintConfig Create(Aki.TDConfigMgr.Component.Fb.IFrequencyPaintConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFrequencyPaintConfig
		{
			FbInstance = instance
		};
	}

	public static IFrequencyPaintConfig CreateFromSetValue(IFrequencyPaintConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFrequencyPaintConfig
		{
			PocoInterface = value
		};
	}

	public IFrequencyPaintConfig_SetValue ToSetValue()
	{
		return new IFrequencyPaintConfig_SetValue
		{
			EntityState = EntityState,
			LineType = LineType,
			SuccessActions = SuccessActions
		};
	}
}
