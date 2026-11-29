using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILoopSeasonChange : IClientSetSeasonStateConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ILoopSeasonChange? FbInstance;

	protected new ILoopSeasonChange_SetValue? PocoInterface;

	private ISeasonLoopConfig _SpringConfigCache;

	private bool _SpringConfigInited;

	private ISeasonLoopConfig _SummerConfigCache;

	private bool _SummerConfigInited;

	private ISeasonLoopConfig _AutumnConfigCache;

	private bool _AutumnConfigInited;

	private ISeasonLoopConfig _WinterConfigCache;

	private bool _WinterConfigInited;

	public override EClientSetSeasonStateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EClientSetSeasonStateType.SwitchSeason;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual bool EnableLoop
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnableLoop;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.EnableLoop;
		}
		set
		{
			GetOrCreatePoco().EnableLoop = value;
		}
	}

	public virtual ISeasonLoopConfig SpringConfig
	{
		get
		{
			if (_SpringConfigInited)
			{
				return _SpringConfigCache;
			}
			_SpringConfigInited = true;
			if (FbInstance != null)
			{
				_SpringConfigCache = ISeasonLoopConfig.Create(FbInstance.SpringConfig);
			}
			else
			{
				_SpringConfigCache = PocoInterface?.SpringConfig;
			}
			return _SpringConfigCache;
		}
		set
		{
			GetOrCreatePoco().SpringConfig = value;
			_SpringConfigInited = false;
		}
	}

	public virtual ISeasonLoopConfig SummerConfig
	{
		get
		{
			if (_SummerConfigInited)
			{
				return _SummerConfigCache;
			}
			_SummerConfigInited = true;
			if (FbInstance != null)
			{
				_SummerConfigCache = ISeasonLoopConfig.Create(FbInstance.SummerConfig);
			}
			else
			{
				_SummerConfigCache = PocoInterface?.SummerConfig;
			}
			return _SummerConfigCache;
		}
		set
		{
			GetOrCreatePoco().SummerConfig = value;
			_SummerConfigInited = false;
		}
	}

	public virtual ISeasonLoopConfig AutumnConfig
	{
		get
		{
			if (_AutumnConfigInited)
			{
				return _AutumnConfigCache;
			}
			_AutumnConfigInited = true;
			if (FbInstance != null)
			{
				_AutumnConfigCache = ISeasonLoopConfig.Create(FbInstance.AutumnConfig);
			}
			else
			{
				_AutumnConfigCache = PocoInterface?.AutumnConfig;
			}
			return _AutumnConfigCache;
		}
		set
		{
			GetOrCreatePoco().AutumnConfig = value;
			_AutumnConfigInited = false;
		}
	}

	public virtual ISeasonLoopConfig WinterConfig
	{
		get
		{
			if (_WinterConfigInited)
			{
				return _WinterConfigCache;
			}
			_WinterConfigInited = true;
			if (FbInstance != null)
			{
				_WinterConfigCache = ISeasonLoopConfig.Create(FbInstance.WinterConfig);
			}
			else
			{
				_WinterConfigCache = PocoInterface?.WinterConfig;
			}
			return _WinterConfigCache;
		}
		set
		{
			GetOrCreatePoco().WinterConfig = value;
			_WinterConfigInited = false;
		}
	}

	private ILoopSeasonChange_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILoopSeasonChange 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILoopSeasonChange_SetValue());
	}

	public static ILoopSeasonChange Create(Aki.TDConfigMgr.Action.Fb.ILoopSeasonChange? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILoopSeasonChange
		{
			FbInstance = instance
		};
	}

	public static ILoopSeasonChange CreateFromSetValue(ILoopSeasonChange_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILoopSeasonChange
		{
			PocoInterface = value
		};
	}

	public new ILoopSeasonChange_SetValue ToSetValue()
	{
		return new ILoopSeasonChange_SetValue
		{
			Type = Type,
			EnableLoop = EnableLoop,
			SpringConfig = SpringConfig,
			SummerConfig = SummerConfig,
			AutumnConfig = AutumnConfig,
			WinterConfig = WinterConfig
		};
	}
}
