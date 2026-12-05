using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISurvivorsRougeSystemConfig : IEnableSystemConfig
{
	protected new Aki.TDConfigMgr.Quest.Fb.ISurvivorsRougeSystemConfig? FbInstance;

	protected new ISurvivorsRougeSystemConfig_SetValue? PocoInterface;

	private List<ISurvivorsRougeSystemVar> _VarsCache;

	private bool _VarsInited;

	public override EEnableSystemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEnableSystemType.GradingSystem;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ISurvivorsRougeSystemVar> Vars
	{
		get
		{
			if (_VarsInited)
			{
				return _VarsCache;
			}
			_VarsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Quest.Fb.ISurvivorsRougeSystemVar> vars = FbInstance.Vars;
				if (vars != null)
				{
					_VarsCache = new List<ISurvivorsRougeSystemVar>(vars.Count);
					for (int i = 0; i < vars.Count; i++)
					{
						_VarsCache.Add(ISurvivorsRougeSystemVar.Create(vars[i]));
					}
				}
			}
			else
			{
				_VarsCache = PocoInterface?.Vars;
			}
			return _VarsCache;
		}
		set
		{
			GetOrCreatePoco().Vars = value;
			_VarsInited = false;
		}
	}

	private ISurvivorsRougeSystemConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISurvivorsRougeSystemConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISurvivorsRougeSystemConfig_SetValue());
	}

	public static ISurvivorsRougeSystemConfig Create(Aki.TDConfigMgr.Quest.Fb.ISurvivorsRougeSystemConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISurvivorsRougeSystemConfig
		{
			FbInstance = instance
		};
	}

	public static ISurvivorsRougeSystemConfig CreateFromSetValue(ISurvivorsRougeSystemConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISurvivorsRougeSystemConfig
		{
			PocoInterface = value
		};
	}

	public new ISurvivorsRougeSystemConfig_SetValue ToSetValue()
	{
		return new ISurvivorsRougeSystemConfig_SetValue
		{
			Type = Type,
			Vars = Vars
		};
	}
}
