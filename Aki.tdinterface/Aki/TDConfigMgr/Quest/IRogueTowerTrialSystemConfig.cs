using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRogueTowerTrialSystemConfig : IEnableSystemConfig
{
	protected new Aki.TDConfigMgr.Quest.Fb.IRogueTowerTrialSystemConfig? FbInstance;

	protected new IRogueTowerTrialSystemConfig_SetValue? PocoInterface;

	private List<IRogueTowerTrialSystemVar> _VarsCache;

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

	public virtual List<IRogueTowerTrialSystemVar> Vars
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
				List<Aki.TDConfigMgr.Quest.Fb.IRogueTowerTrialSystemVar> vars = FbInstance.Vars;
				if (vars != null)
				{
					_VarsCache = new List<IRogueTowerTrialSystemVar>(vars.Count);
					for (int i = 0; i < vars.Count; i++)
					{
						_VarsCache.Add(IRogueTowerTrialSystemVar.Create(vars[i]));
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

	private IRogueTowerTrialSystemConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRogueTowerTrialSystemConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRogueTowerTrialSystemConfig_SetValue());
	}

	public static IRogueTowerTrialSystemConfig Create(Aki.TDConfigMgr.Quest.Fb.IRogueTowerTrialSystemConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRogueTowerTrialSystemConfig
		{
			FbInstance = instance
		};
	}

	public static IRogueTowerTrialSystemConfig CreateFromSetValue(IRogueTowerTrialSystemConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRogueTowerTrialSystemConfig
		{
			PocoInterface = value
		};
	}

	public new IRogueTowerTrialSystemConfig_SetValue ToSetValue()
	{
		return new IRogueTowerTrialSystemConfig_SetValue
		{
			Type = Type,
			Vars = Vars
		};
	}
}
