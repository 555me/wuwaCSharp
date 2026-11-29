using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISubScreenModeExit : ISubScreenModeConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ISubScreenModeExit? FbInstance;

	protected new ISubScreenModeExit_SetValue? PocoInterface;

	private List<ISetSubScreenData> _ExitConfigsCache;

	private bool _ExitConfigsInited;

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

	public virtual List<ISetSubScreenData> ExitConfigs
	{
		get
		{
			if (_ExitConfigsInited)
			{
				return _ExitConfigsCache;
			}
			_ExitConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ISetSubScreenData> exitConfigs = FbInstance.ExitConfigs;
				if (exitConfigs != null)
				{
					_ExitConfigsCache = new List<ISetSubScreenData>(exitConfigs.Count);
					for (int i = 0; i < exitConfigs.Count; i++)
					{
						_ExitConfigsCache.Add(ISetSubScreenData.Create(exitConfigs[i]));
					}
				}
			}
			else
			{
				_ExitConfigsCache = PocoInterface?.ExitConfigs;
			}
			return _ExitConfigsCache;
		}
		set
		{
			GetOrCreatePoco().ExitConfigs = value;
			_ExitConfigsInited = false;
		}
	}

	private ISubScreenModeExit_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISubScreenModeExit 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISubScreenModeExit_SetValue());
	}

	public static ISubScreenModeExit Create(Aki.TDConfigMgr.Action.Fb.ISubScreenModeExit? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISubScreenModeExit
		{
			FbInstance = instance
		};
	}

	public static ISubScreenModeExit CreateFromSetValue(ISubScreenModeExit_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISubScreenModeExit
		{
			PocoInterface = value
		};
	}

	public new ISubScreenModeExit_SetValue ToSetValue()
	{
		return new ISubScreenModeExit_SetValue
		{
			Type = Type,
			ExitConfigs = ExitConfigs
		};
	}
}
