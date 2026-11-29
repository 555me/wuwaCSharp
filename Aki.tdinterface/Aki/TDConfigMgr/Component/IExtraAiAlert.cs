using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IExtraAiAlert
{
	protected Aki.TDConfigMgr.Component.Fb.IExtraAiAlert? FbInstance;

	protected IExtraAiAlert_SetValue? PocoInterface;

	private List<IStateAlert>? _SelfStateAlertCache;

	private bool _SelfStateAlertInited;

	public virtual int? MoveAlert
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MoveAlert;
			}
			return PocoInterface?.MoveAlert;
		}
		set
		{
			GetOrCreatePoco().MoveAlert = value;
		}
	}

	public virtual int? StopAlert
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StopAlert;
			}
			return PocoInterface?.StopAlert;
		}
		set
		{
			GetOrCreatePoco().StopAlert = value;
		}
	}

	public virtual List<IStateAlert>? SelfStateAlert
	{
		get
		{
			if (_SelfStateAlertInited)
			{
				return _SelfStateAlertCache;
			}
			_SelfStateAlertInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IStateAlert> selfStateAlert = FbInstance.SelfStateAlert;
				if (selfStateAlert != null)
				{
					_SelfStateAlertCache = new List<IStateAlert>(selfStateAlert.Count);
					for (int i = 0; i < selfStateAlert.Count; i++)
					{
						_SelfStateAlertCache.Add(IStateAlert.Create(selfStateAlert[i]));
					}
				}
			}
			else
			{
				_SelfStateAlertCache = PocoInterface?.SelfStateAlert;
			}
			return _SelfStateAlertCache;
		}
		set
		{
			GetOrCreatePoco().SelfStateAlert = value;
			_SelfStateAlertInited = false;
		}
	}

	private IExtraAiAlert_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExtraAiAlert 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExtraAiAlert_SetValue());
	}

	public static IExtraAiAlert Create(Aki.TDConfigMgr.Component.Fb.IExtraAiAlert? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExtraAiAlert
		{
			FbInstance = instance
		};
	}

	public static IExtraAiAlert CreateFromSetValue(IExtraAiAlert_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExtraAiAlert
		{
			PocoInterface = value
		};
	}

	public IExtraAiAlert_SetValue ToSetValue()
	{
		return new IExtraAiAlert_SetValue
		{
			MoveAlert = MoveAlert,
			StopAlert = StopAlert,
			SelfStateAlert = SelfStateAlert
		};
	}
}
