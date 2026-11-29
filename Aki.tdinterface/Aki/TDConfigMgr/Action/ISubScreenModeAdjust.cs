using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISubScreenModeAdjust : ISubScreenModeConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ISubScreenModeAdjust? FbInstance;

	protected new ISubScreenModeAdjust_SetValue? PocoInterface;

	private List<ISetSubScreenData> _AdjustConfigsCache;

	private bool _AdjustConfigsInited;

	public override ESubScreenOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESubScreenOperationType.Init;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ISetSubScreenData> AdjustConfigs
	{
		get
		{
			if (_AdjustConfigsInited)
			{
				return _AdjustConfigsCache;
			}
			_AdjustConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ISetSubScreenData> adjustConfigs = FbInstance.AdjustConfigs;
				if (adjustConfigs != null)
				{
					_AdjustConfigsCache = new List<ISetSubScreenData>(adjustConfigs.Count);
					for (int i = 0; i < adjustConfigs.Count; i++)
					{
						_AdjustConfigsCache.Add(ISetSubScreenData.Create(adjustConfigs[i]));
					}
				}
			}
			else
			{
				_AdjustConfigsCache = PocoInterface?.AdjustConfigs;
			}
			return _AdjustConfigsCache;
		}
		set
		{
			GetOrCreatePoco().AdjustConfigs = value;
			_AdjustConfigsInited = false;
		}
	}

	private ISubScreenModeAdjust_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISubScreenModeAdjust 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISubScreenModeAdjust_SetValue());
	}

	public static ISubScreenModeAdjust Create(Aki.TDConfigMgr.Action.Fb.ISubScreenModeAdjust? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISubScreenModeAdjust
		{
			FbInstance = instance
		};
	}

	public static ISubScreenModeAdjust CreateFromSetValue(ISubScreenModeAdjust_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISubScreenModeAdjust
		{
			PocoInterface = value
		};
	}

	public new ISubScreenModeAdjust_SetValue ToSetValue()
	{
		return new ISubScreenModeAdjust_SetValue
		{
			Type = Type,
			AdjustConfigs = AdjustConfigs
		};
	}
}
