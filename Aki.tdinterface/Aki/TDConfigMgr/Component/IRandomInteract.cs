using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRandomInteract
{
	protected Aki.TDConfigMgr.Component.Fb.IRandomInteract? FbInstance;

	protected IRandomInteract_SetValue? PocoInterface;

	private List<IRandomInteractOption> _OptionsCache;

	private bool _OptionsInited;

	public virtual int RandomCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RandomCount;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RandomCount;
		}
		set
		{
			GetOrCreatePoco().RandomCount = value;
		}
	}

	public virtual List<IRandomInteractOption> Options
	{
		get
		{
			if (_OptionsInited)
			{
				return _OptionsCache;
			}
			_OptionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IRandomInteractOption> options = FbInstance.Options;
				if (options != null)
				{
					_OptionsCache = new List<IRandomInteractOption>(options.Count);
					for (int i = 0; i < options.Count; i++)
					{
						_OptionsCache.Add(IRandomInteractOption.Create(options[i]));
					}
				}
			}
			else
			{
				_OptionsCache = PocoInterface?.Options;
			}
			return _OptionsCache;
		}
		set
		{
			GetOrCreatePoco().Options = value;
			_OptionsInited = false;
		}
	}

	private IRandomInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRandomInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRandomInteract_SetValue());
	}

	public static IRandomInteract Create(Aki.TDConfigMgr.Component.Fb.IRandomInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRandomInteract
		{
			FbInstance = instance
		};
	}

	public static IRandomInteract CreateFromSetValue(IRandomInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRandomInteract
		{
			PocoInterface = value
		};
	}

	public IRandomInteract_SetValue ToSetValue()
	{
		return new IRandomInteract_SetValue
		{
			RandomCount = RandomCount,
			Options = Options
		};
	}
}
